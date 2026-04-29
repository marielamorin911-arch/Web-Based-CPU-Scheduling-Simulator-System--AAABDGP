using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CPUScheduler
{
    public partial class Default : Page
    {
        private string connStr =
            ConfigurationManager.ConnectionStrings["cpu_simulationDB"].ConnectionString;

        private List<ProcessItem> Processes
        {
            get
            {
                if (ViewState["Processes"] == null)
                    ViewState["Processes"] = new List<ProcessItem>();
                return (List<ProcessItem>)ViewState["Processes"];
            }
            set { ViewState["Processes"] = value; }
        }

        private List<Result> LastResults
        {
            get
            {
                if (ViewState["Results"] == null)
                    ViewState["Results"] = new List<Result>();
                return (List<Result>)ViewState["Results"];
            }
            set { ViewState["Results"] = value; }
        }

        private List<GanttSlot> LastGantt
        {
            get
            {
                if (ViewState["Gantt"] == null)
                    ViewState["Gantt"] = new List<GanttSlot>();
                return (List<GanttSlot>)ViewState["Gantt"];
            }
            set { ViewState["Gantt"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["Theme"] = "Dark";
                ViewState["Algorithm"] = "FCFS";
                lblAlgoTitle.Text = "First Come First Serve (FCFS)";
            }

            // Must run on EVERY postback — not just first load
            ApplyTheme();
            HighlightActiveButton();
            ApplyQuantumVisibility(); // TextBox.Style is NOT saved in ViewState
        }

        // ALGORITHM SELECTION 

        protected void Algorithm_Click(object sender, EventArgs e)
        {
            string algo = ((Button)sender).CommandArgument;
            ViewState["Algorithm"] = algo;

            if (algo == "FCFS") lblAlgoTitle.Text = "First Come First Serve (FCFS)";
            else if (algo == "RR") lblAlgoTitle.Text = "Round Robin (RR)";
            else if (algo == "SJF") lblAlgoTitle.Text = "Shortest Job First – Non-Preemptive (SJF)";

            litResult.Text = "";
        }

        private void HighlightActiveButton()
        {
            string algo = ViewState["Algorithm"]?.ToString() ?? "FCFS";
            btnFCFS.CssClass = (algo == "FCFS") ? "algo-btn active" : "algo-btn";
            btnRR.CssClass = (algo == "RR") ? "algo-btn active" : "algo-btn";
            btnSJF.CssClass = (algo == "SJF") ? "algo-btn active" : "algo-btn";
        }

        private void ApplyQuantumVisibility()
        {
            string algo = ViewState["Algorithm"]?.ToString() ?? "FCFS";
            txtQuantum.Style["display"] = (algo == "RR") ? "inline-block" : "none";
        }

        // ADD PROCESS 

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string pid = txtPID.Text.Trim();
            string sArrival = txtArrival.Text.Trim();
            string sBurst = txtBurst.Text.Trim();
            string algo = ViewState["Algorithm"]?.ToString() ?? "FCFS";

            if (string.IsNullOrEmpty(pid) || string.IsNullOrEmpty(sArrival) || string.IsNullOrEmpty(sBurst))
            {
                litResult.Text = Err("Please fill in Process ID, Arrival Time, and Burst Time.");
                return;
            }

            if (!int.TryParse(sArrival, out int at) || at < 0)
            {
                litResult.Text = Err("Arrival Time must be a non-negative integer.");
                return;
            }

            if (!int.TryParse(sBurst, out int bt) || bt <= 0)
            {
                litResult.Text = Err("Burst Time must be a positive integer.");
                return;
            }

            // Duplicate PID guard
            if (Processes.Any(p => p.ProcessID.Equals(pid, StringComparison.OrdinalIgnoreCase)))
            {
                litResult.Text = Err("Process ID '" + pid + "' already exists.");
                return;
            }

            int qt = 0;
            if (algo == "RR")
            {
                if (!int.TryParse(txtQuantum.Text.Trim(), out qt) || qt <= 0)
                {
                    litResult.Text = Err("Time Quantum must be a positive integer for Round Robin.");
                    return;
                }
            }

            var list = Processes;
            list.Add(new ProcessItem
            {
                ProcessID = pid,
                ArrivalTime = at,
                BurstTime = bt,
                TimeQuantum = qt
            });
            Processes = list;

            BindGrid();
            txtPID.Text = txtArrival.Text = txtBurst.Text = txtQuantum.Text = "";
            litResult.Text = "";
        }

        // GRIDVIEW EVENTS 

        private void BindGrid()
        {
            gvProcesses.DataSource = Processes;
            gvProcesses.DataBind();

            string algo = ViewState["Algorithm"]?.ToString() ?? "FCFS";
            bool isRR = (algo == "RR");

            // Column index 3 = Time Quantum column
            gvProcesses.Columns[3].Visible = isRR;
        }

        protected void gvProcesses_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvProcesses.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void gvProcesses_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvProcesses.EditIndex = -1;
            BindGrid();
        }

        protected void gvProcesses_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int idx = e.RowIndex;
            GridViewRow row = gvProcesses.Rows[idx];

            string pid = gvProcesses.DataKeys[idx].Value.ToString();

            string sArrival = ((TextBox)row.Cells[1].Controls[0]).Text.Trim();
            string sBurst = ((TextBox)row.Cells[2].Controls[0]).Text.Trim();
            string sQuantum = ((TextBox)row.Cells[3].Controls[0]).Text.Trim();

            if (!int.TryParse(sArrival, out int at) || at < 0 ||
                !int.TryParse(sBurst, out int bt) || bt <= 0)
            {
                litResult.Text = Err("Update failed: Arrival must be >= 0 and Burst must be > 0.");
                gvProcesses.EditIndex = -1;
                BindGrid();
                return;
            }

            int.TryParse(sQuantum, out int qt);

            var list = Processes;
            ProcessItem proc = list.FirstOrDefault(p => p.ProcessID == pid);
            if (proc != null)
            {
                proc.ArrivalTime = at;
                proc.BurstTime = bt;
                proc.TimeQuantum = qt;
            }
            Processes = list;

            gvProcesses.EditIndex = -1;
            BindGrid();
        }

        protected void gvProcesses_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            var list = Processes;
            list.RemoveAt(e.RowIndex);
            Processes = list;
            gvProcesses.EditIndex = -1;
            BindGrid();
        }

        // RUN SIMULATION 

        protected void btnRun_Click(object sender, EventArgs e)
        {
            if (Processes.Count == 0)
            {
                litResult.Text = Err("No processes added yet. Please add at least one process.");
                return;
            }

            string algo = ViewState["Algorithm"]?.ToString() ?? "FCFS";
            List<Result> results = new List<Result>();
            List<GanttSlot> gantt = new List<GanttSlot>();

            if (algo == "FCFS")
            {
                RunFCFS(out results, out gantt);
            }
            else if (algo == "SJF")
            {
                RunSJF(out results, out gantt);
            }
            else if (algo == "RR")
            {
                int tq = 0;

                if (!int.TryParse(txtQuantum.Text.Trim(), out tq) || tq <= 0)
                    tq = Processes
                            .Where(p => p.TimeQuantum > 0)
                            .Select(p => p.TimeQuantum)
                            .FirstOrDefault();

                if (tq <= 0)
                {
                    litResult.Text = Err("Round Robin requires a valid Time Quantum (e.g. 2, 3, 5).");
                    return;
                }

                RunRoundRobin(tq, out results, out gantt);
            }

            LastResults = results;
            LastGantt = gantt;
            litResult.Text = BuildOutput(results, gantt);
        }

        // FCFS 

        private void RunFCFS(out List<Result> results, out List<GanttSlot> gantt)
        {
            results = new List<Result>();
            gantt = new List<GanttSlot>();

            var procs = Processes
                .OrderBy(p => p.ArrivalTime)
                .ThenBy(p => p.ProcessID)
                .ToList();

            int time = 0;

            foreach (ProcessItem p in procs)
            {
                if (time < p.ArrivalTime) time = p.ArrivalTime; // idle gap

                int wt = time - p.ArrivalTime;
                int tat = wt + p.BurstTime;

                gantt.Add(new GanttSlot { PID = p.ProcessID, Start = time, End = time + p.BurstTime });
                results.Add(new Result { PID = p.ProcessID, WT = wt, TAT = tat });

                time += p.BurstTime;
            }
        }

        // SJF (Non-Preemptive) 

        private void RunSJF(out List<Result> results, out List<GanttSlot> gantt)
        {
            results = new List<Result>();
            gantt = new List<GanttSlot>();

            var temp = new List<ProcessItem>(Processes);
            int time = 0;

            while (temp.Count > 0)
            {
                var available = temp
                    .Where(proc => proc.ArrivalTime <= time)
                    .OrderBy(proc => proc.BurstTime)
                    .ThenBy(proc => proc.ArrivalTime)
                    .ToList();

                if (available.Count == 0)
                {
                    time = temp.Min(proc => proc.ArrivalTime);
                    continue;
                }

                ProcessItem p = available.First();
                temp.Remove(p);

                int wt = time - p.ArrivalTime;
                int tat = wt + p.BurstTime;

                gantt.Add(new GanttSlot { PID = p.ProcessID, Start = time, End = time + p.BurstTime });
                results.Add(new Result { PID = p.ProcessID, WT = wt, TAT = tat });

                time += p.BurstTime;
            }
        }

        // Round Robin 

        private void RunRoundRobin(int tq, out List<Result> results, out List<GanttSlot> gantt)
        {
            results = new List<Result>();
            gantt = new List<GanttSlot>();

            var procs = Processes.OrderBy(p => p.ArrivalTime).ToList();
            var remaining = procs.ToDictionary(p => p.ProcessID, p => p.BurstTime);
            var queue = new Queue<ProcessItem>();

            int time = 0;
            int i = 0;

            // Seed queue with processes already present at t = 0
            while (i < procs.Count && procs[i].ArrivalTime <= time)
                queue.Enqueue(procs[i++]);

            // If queue still empty, jump to first arrival
            if (queue.Count == 0 && i < procs.Count)
            {
                time = procs[i].ArrivalTime;
                queue.Enqueue(procs[i++]);
            }

            while (queue.Count > 0)
            {
                ProcessItem p = queue.Dequeue();
                int execTime = Math.Min(tq, remaining[p.ProcessID]);

                gantt.Add(new GanttSlot { PID = p.ProcessID, Start = time, End = time + execTime });
                time += execTime;
                remaining[p.ProcessID] -= execTime;

                // Admit any processes that arrived during this slice
                while (i < procs.Count && procs[i].ArrivalTime <= time)
                    queue.Enqueue(procs[i++]);

                if (remaining[p.ProcessID] > 0)
                {
                    queue.Enqueue(p); 
                }
                else
                {
                    int tat = time - p.ArrivalTime;
                    int wt = tat - p.BurstTime;
                    results.Add(new Result { PID = p.ProcessID, WT = wt, TAT = tat });
                }

                // Queue drained but processes still waiting → jump ahead
                if (queue.Count == 0 && i < procs.Count)
                {
                    time = procs[i].ArrivalTime;
                    queue.Enqueue(procs[i++]);
                }
            }
        }

        //  OUTPUT BUILDER (Visual Gantt + Table + Averages) 

        private string BuildOutput(List<Result> results, List<GanttSlot> gantt)
        {
            var sb = new StringBuilder();

            // Gantt Chart
            sb.Append("<h3 style='color:#4caf50;margin-bottom:8px;'>&#128202; Gantt Chart</h3>");
            sb.Append("<div style='overflow-x:auto;'>");

            sb.Append("<div style='display:flex;align-items:stretch;min-width:max-content;'>");
            foreach (GanttSlot g in gantt)
            {
                int w = Math.Max((g.End - g.Start) * 45, 50);
                sb.Append(
                    "<div style='min-width:" + w + "px;" +
                    "background:#2e7d32;border:1px solid #1b5e20;" +
                    "padding:10px 4px;text-align:center;" +
                    "color:white;font-weight:bold;font-size:13px;'>" +
                    g.PID +
                    "<br/><small style='font-weight:normal;font-size:10px;'>" +
                    "[" + g.Start + "&ndash;" + g.End + "]" +
                    "</small></div>");
            }
            sb.Append("</div>");

            // Timeline ticks
            sb.Append("<div style='display:flex;min-width:max-content;'>");
            foreach (GanttSlot g in gantt)
            {
                int w = Math.Max((g.End - g.Start) * 45, 50);
                sb.Append(
                    "<div style='min-width:" + w + "px;" +
                    "font-size:11px;color:#aaa;" +
                    "border-left:1px solid #555;" +
                    "padding-left:3px;margin-top:2px;'>" + g.Start + "</div>");
            }
            if (gantt.Count > 0)
            {
                sb.Append(
                    "<div style='font-size:11px;color:#aaa;" +
                    "border-left:1px solid #555;" +
                    "padding-left:3px;margin-top:2px;'>" +
                    gantt[gantt.Count - 1].End + "</div>");
            }
            sb.Append("</div></div><br/>");

            // Results Table
            sb.Append("<h3 style='color:#4caf50;margin-bottom:8px;'>&#128203; Process Results</h3>");
            sb.Append("<div style='overflow-x:auto;'>");
            sb.Append("<table class='grid' style='width:100%;'>");
            sb.Append("<tr>" +
                      "<th>Process ID</th>" +
                      "<th>Waiting Time</th>" +
                      "<th>Turnaround Time</th>" +
                      "</tr>");

            double totalWT = 0, totalTAT = 0;
            foreach (Result r in results.OrderBy(r => r.PID))
            {
                totalWT += r.WT;
                totalTAT += r.TAT;
                sb.Append(
                    "<tr><td>" + r.PID + "</td>" +
                    "<td>" + r.WT + "</td>" +
                    "<td>" + r.TAT + "</td></tr>");
            }
            sb.Append("</table></div>");

            // Average Boxes
            double avgWT = totalWT / results.Count;
            double avgTAT = totalTAT / results.Count;

            sb.Append("<div class='avg-container'>");
            sb.Append(
                "<div class='avg-box'>Average Waiting Time" +
                "<span>" + avgWT.ToString("F2") + " ms</span></div>");
            sb.Append(
                "<div class='avg-box'>Average Turnaround Time" +
                "<span>" + avgTAT.ToString("F2") + " ms</span></div>");
            sb.Append("</div>");

            return sb.ToString();
        }

        // RESET

        protected void btnReset_Click(object sender, EventArgs e)
        {
            Processes = new List<ProcessItem>();
            LastResults = new List<Result>();
            LastGantt = new List<GanttSlot>();

            gvProcesses.DataSource = null;
            gvProcesses.DataBind();

            litResult.Text = "";
            ViewState["Algorithm"] = "FCFS";
            lblAlgoTitle.Text = "First Come First Serve (FCFS)";
            txtPID.Text = txtArrival.Text = txtBurst.Text = txtQuantum.Text = "";
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (LastResults.Count == 0)
            {
                litResult.Text += Err("No results to save. Run the simulation first.");
                return;
            }

            string algo = ViewState["Algorithm"]?.ToString() ?? "FCFS";

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // 1. Upsert each process into the Process table
                    //    (required before inserting Results rows due to FK constraint)
                    foreach (Result r in LastResults)
                    {
                        ProcessItem proc = Processes.FirstOrDefault(p => p.ProcessID == r.PID);
                        if (proc != null)
                        {
                            SqlCommand procCmd = new SqlCommand(
                                "IF NOT EXISTS (SELECT 1 FROM Process WHERE ProcessID = @pid) " +
                                "INSERT INTO Process (ProcessID, ArrivalTime, BurstTime) " +
                                "VALUES (@pid, @at, @bt)", conn);
                            procCmd.Parameters.AddWithValue("@pid", proc.ProcessID);
                            procCmd.Parameters.AddWithValue("@at", proc.ArrivalTime);
                            procCmd.Parameters.AddWithValue("@bt", proc.BurstTime);
                            procCmd.ExecuteNonQuery();
                        }
                    }

                    // 2. Insert Simulation row and retrieve generated SimulationID
                    SqlCommand simCmd = new SqlCommand(
                        "INSERT INTO Simulations (AlgorithmType) " +
                        "OUTPUT INSERTED.SimulationID VALUES (@algo)", conn);
                    simCmd.Parameters.AddWithValue("@algo", algo);
                    int simID = (int)simCmd.ExecuteScalar();

                    // 3. Insert one Results row per process
                    foreach (Result r in LastResults)
                    {
                        SqlCommand resCmd = new SqlCommand(
                            "INSERT INTO Results " +
                            "(SimulationID, ProcessID, WaitingTime, TurnaroundTime) " +
                            "VALUES (@sid, @pid, @wt, @tat)", conn);
                        resCmd.Parameters.AddWithValue("@sid", simID);
                        resCmd.Parameters.AddWithValue("@pid", r.PID);
                        resCmd.Parameters.AddWithValue("@wt", r.WT);
                        resCmd.Parameters.AddWithValue("@tat", r.TAT);
                        resCmd.ExecuteNonQuery();
                    }
                }

                litResult.Text +=
                    "<p style='color:#4caf50;font-weight:bold;'>" +
                    "&#10003; Results saved successfully to the database!</p>";
            }
            catch (Exception ex)
            {
                litResult.Text +=
                    "<p style='color:#f44336;'>&#10007; Database error: " + ex.Message + "</p>";
            }
        }

        // ── THEME ──────────────────────────────────────────────────────────────

        protected void btnTheme_Click(object sender, EventArgs e)
        {
            string current = ViewState["Theme"]?.ToString() ?? "Dark";
            ViewState["Theme"] = (current == "Dark") ? "Light" : "Dark";
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            bool isDark = (ViewState["Theme"]?.ToString() ?? "Dark") == "Dark";
            pageBody.Attributes["class"] = isDark ? "dark-mode" : "light-mode";
            btnTheme.Text = isDark ? "⚫️" : "💡";
        }

        private string Err(string msg)
        {
            return "<p style='color:#f44336;font-weight:bold;'>&#9888; " + msg + "</p>";
        }

        // MODEL CLASSES

        [Serializable]
        public class ProcessItem
        {
            public string ProcessID { get; set; }
            public int ArrivalTime { get; set; }
            public int BurstTime { get; set; }
            public int TimeQuantum { get; set; }
        }

        [Serializable]
        public class Result
        {
            public string PID { get; set; }
            public int WT { get; set; }
            public int TAT { get; set; }
        }

        [Serializable]
        public class GanttSlot
        {
            public string PID { get; set; }
            public int Start { get; set; }
            public int End { get; set; }
        }
    }
}