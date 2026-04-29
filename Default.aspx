<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="CPUScheduler.Default" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>CPU Scheduler</title>

    <style>
        body {
            margin: 0;
            font-family: 'Segoe UI';
            background: #0d1117;
            color: #e6edf3;
        }

        .container {
            display: flex;
            height: 100vh;
        }

        .header {
            background:#0f7b0f;
            padding:20px
        }

        .header-title {
            font:700 30px Segoe UI;
            color:#fff
        }

        .header-subtitle {
            font-size:14px;
            color:#d9ffd9; 
            font-style:italic;}

        /* Sidebar / Left Panel*/
        .sidebar {
            width: 260px;
            height: 100vh;
            background: #161b22;
            display: flex;
            flex-direction: column;
            border-left: 2px solid #30363d;
  
        }

       /* FULL HEIGHT BUTTONS */
       .algo-btn {
            flex: 1; 
            width: 100%;
            border: none;
            background: #0d1117;
            color: #e6edf3;
            font-size: 16px;
            cursor: pointer;
            border-bottom: 1px solid #30363d;
            transition: 0.3s;
        }

       .algo-btn:hover {
            background: #21262d;
        }

        /* ACTIVE (SELECTED) */
       .algo-btn.active {
            background: #ffffff;
            color: #000000;
            font-weight: bold;
        }

        /* Main Panel */
        .main {
            flex: 1;
            padding: 30px;
            border-right: 2px solid #ccc;
            border-left: 5px solid #30363d;
            
        }

        .algo-title {
            display: block;
            font-size: 26px;
            font-weight: bold;
            text-align: center;
            color: darkgreen; 
            margin-bottom: 15px;
            letter-spacing: 1px;
            font-family: Candara;
        }

        .form-row {
            display: flex;
            width: 100%;
            gap: 10px;
            margin-bottom: 20px;
        }

        .input {
            flex: 1;
            padding: 10px;
            background: #161b22;
            border: 1px solid #30363d;
            color: white;
            border-radius: 6px;
        }

        .btn-add {
            background-color: deeppink;
            border: none;
            padding: 10px 15px;
            color: white;
            border-radius: 6px;
            cursor: pointer;
        }

        .btn-add:hover {
            background: #cec5c5;
        }

        /* Grid */
        .grid {
            width: 100%;
            background: #161b22;
            border-collapse: collapse;
            margin-top: 10px;
        }

        .grid th, .grid td {
            border: 1px solid #30363d;
            padding: 10px;
            text-align: center;
        }

        .grid th {
            background: #21262d;
        }

        /* Buttons */
        .buttons {
            margin-top: 20px;
        }

        .btn-run {
            background: orange;
            padding: 12px 20px;
            border: none;
            border-radius: 6px;
            margin-left: 50px;
            cursor: pointer;
        }

        .btn-reset {
            background: red;
            padding: 12px 20px;
            border: none;
            border-radius: 6px;
            margin-left: 700px;
            cursor: pointer;
            
        }

        .result-box {
            margin-top: 25px;
            background: #161b22;
            padding: 15px;
            border-radius: 8px;
            border: 1px solid #30363d;
        }

        .avg-container {
            display: flex;
            gap: 15px;
            margin-top: 20px;
            justify-content: center;
        }

        .avg-box {
            background-color: #f5f5f5;
            border-left: 5px solid #2e7d32;
            padding: 15px;
            text-align: center;
            font-family: 'Segoe UI', Arial, sans-serif;
            font-size: 14px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
            color: black;
       }

       .avg-box span {
            display: block;
            font-size: 22px;
            font-weight: bold;
            color: #2e7d32;
            margin-top: 5px;
       }

        .btn-save {
            width: 100%;                 
            padding: 10px;
            margin-top: 8px;
            background-color: #b200ff;   
            color: white;
            border: none;
            font-size: 14px;
            cursor: pointer;
       }
        .btn-save:hover {
            background-color: #e2d8d8;
       }

        /* LIGHT MODE (default) */
       
       body {
           margin: 0;
           font-family: 'Segoe UI';
           background: #f5f5f5;
           color: #1a1a1a;
       }
       /* DARK MODE (default active) */
       .dark-mode {
           background: #0d1117;
           color: #e6edf3;
       }

        

.light-mode {
    background: #f5f5f5;
    color: #1a1a1a;
}

.light-mode .sidebar {
    background: #e9e9e9;
}

.light-mode .main {
    background: #f5f5f5;
}

.light-mode .grid {
    background: #ffffff;
    color: #000;
}

.light-mode .grid th {
    background: #e0e0e0;
}

.light-mode .input {
    background: #ffffff;
    color: #000;
    border: 1px solid #ccc;
}

.light-mode .result-box {
    background: #ffffff;
    color: #000;
}

.light-mode .algo-btn {
    background: #ffffff;
    color: #000;
}

.light-mode .algo-btn:hover {
    background: #dcdcdc;
}


.dark-mode {
    background: #0d1117;
    color: #e6edf3;
}

.dark-mode .sidebar {
    background: #161b22;
}

.dark-mode .main {
    background: #0d1117;
}

.dark-mode .grid {
    background: #161b22;
    color: #fff;
}

.dark-mode .grid th {
    background: #21262d;
}

.dark-mode .input {
    background: #161b22;
    color: white;
    border: 1px solid #30363d;
}

.dark-mode .result-box {
    background: #161b22;
}

.dark-mode .algo-btn {
    background: #0d1117;
    color: #e6edf3;
}
       
    </style>
</head>

<body id="pageBody" runat="server">

<form id="form1" runat="server">

    <!-- THEME BUTTON (move inside main form) -->
    <div style="position:absolute; top:10px; right:10px;">
        <asp:Button ID="btnTheme" runat="server" 
            Text="🌙" 
            OnClick="btnTheme_Click" 
            style="background:#0f7b0f; border:none; cursor:pointer; font-size:18px; padding:6px 10px;" />
    </div>

    <center>
<div class="header">
    <div class="header-title">AAABDGP Schedystor</div>
    <div class="header-subtitle">A Web-Based CPU Scheduling Simulator System</div>
</div>
        </center>
<div class="container">

    <!-- SIDEBAR -->
   <div class="sidebar">

       <br /><p style="color:cornflowerblue;text-align:center;font-style:oblique;"> ⚛️ Scheduling Algorithm Selection</p><br />

    <asp:Button ID="btnFCFS" runat="server" Text="First Come First Serve"
        CssClass="algo-btn active" OnClick="Algorithm_Click" CommandArgument="FCFS" />

    <asp:Button ID="btnRR" runat="server" Text="Round Robin"
        CssClass="algo-btn" OnClick="Algorithm_Click" CommandArgument="RR" />

    <asp:Button ID="btnSJF" runat="server" Text="Shortest Job First"
        CssClass="algo-btn" OnClick="Algorithm_Click" CommandArgument="SJF" />

</div>

    <!-- MAIN CONTENT -->
    <div class="main">

        <asp:Label ID="lblAlgoTitle" runat="server" CssClass="algo-title" Text="Select Algorithm"></asp:Label><hr /><br />

        <!-- INPUT -->
        <div class="form-row">
            <asp:TextBox ID="txtPID" runat="server" CssClass="input" placeholder="Process ID"></asp:TextBox>
            <asp:TextBox ID="txtArrival" runat="server" CssClass="input" placeholder="Arrival Time"></asp:TextBox>
            <asp:TextBox ID="txtBurst" runat="server" CssClass="input" placeholder="Burst Time"></asp:TextBox>
            <asp:TextBox ID="txtQuantum" runat="server" CssClass="input" 
    placeholder="Time Quantum" style="display:none;"></asp:TextBox>
            <asp:Button ID="btnAdd" runat="server" Text="+  Add Process"
                CssClass="btn-add" OnClick="btnAdd_Click" />
        </div>

        <!-- TABLE -->
       <asp:GridView ID="gvProcesses" runat="server"
    AutoGenerateColumns="false"
    CssClass="grid"
           OnRowEditing="gvProcesses_RowEditing"
OnRowUpdating="gvProcesses_RowUpdating"
OnRowDeleting="gvProcesses_RowDeleting"
OnRowCancelingEdit="gvProcesses_RowCancelingEdit"
    DataKeyNames="ProcessID">

    <Columns>

        <asp:BoundField DataField="ProcessID" HeaderText="Process ID" />
        <asp:BoundField DataField="ArrivalTime" HeaderText="Arrival Time" />
        <asp:BoundField DataField="BurstTime" HeaderText="Burst Time" />
        <asp:BoundField DataField="TimeQuantum" HeaderText="Time Quantum" />

       <asp:CommandField ShowEditButton="true" ShowDeleteButton="true" ButtonType="Button" />

    </Columns>
</asp:GridView>

        <!-- BUTTONS -->
        <div class="buttons">
            
            <asp:Button ID="btnRun" runat="server" Text="RUN SIMULATION"
                CssClass="btn-run" OnClick="btnRun_Click" />

            <asp:Button ID="btnReset" runat="server" Text="RESET"
                CssClass="btn-reset" OnClick="btnReset_Click" />
                
        </div>

        <!-- RESULT -->
        <div class="result-box">
            <asp:Literal ID="litResult" runat="server"></asp:Literal><br />
            <asp:Button ID="btnSave" runat="server" Text="SAVE RESULTS" CssClass="btn-save" OnClick="btnSave_Click" />
        </div>

    </div>

</div>

</form>
</body>
</html>

