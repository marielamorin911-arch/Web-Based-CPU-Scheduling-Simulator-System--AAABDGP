CREATE DATABASE cpu_web_DB;

USE cpu_web_DB;


CREATE TABLE Process (
    ProcessID   VARCHAR(10) NOT NULL,
    ArrivalTime INT         NOT NULL,
    BurstTime   INT         NOT NULL,
    CONSTRAINT PK_Process PRIMARY KEY (ProcessID)
);

CREATE TABLE Simulations (
    SimulationID  INT         IDENTITY PRIMARY KEY,
    AlgorithmType VARCHAR(50) NOT NULL,
    DateCreated   DATETIME    NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Results (
    ResultID       INT         IDENTITY PRIMARY KEY,
    SimulationID   INT         NOT NULL,
    ProcessID      VARCHAR(10) NOT NULL,
    WaitingTime    INT         NOT NULL,
    TurnaroundTime INT         NOT NULL,

    CONSTRAINT FK_Results_Simulations
        FOREIGN KEY (SimulationID) REFERENCES Simulations(SimulationID),

    CONSTRAINT FK_Results_Process
        FOREIGN KEY (ProcessID) REFERENCES Process(ProcessID)
);

USE cpu_web_DB;

SELECT * FROM Process;
SELECT * FROM Simulations;
SELECT * FROM Results;