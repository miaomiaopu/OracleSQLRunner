# OracleSQLRunner

Run Oracle SQL scripts by sqlplus command.

# Prerequisites

- .NET 8.0 SDK or later installed on your machine.

- Oracle Instant Client installed and configured.

# Getting Started

Update your connection string and sqlplus.exe in `defalut.json`.

Start program.

Then input your sql files dir path. Refresh.

There will show your sql files, connect Oracle Database.

Last, Exec them. And Waiting.

# defalut.json example

```json
{
  "Filter": {
    "Mode": "BlackList",
    "WhiteList": [ ".sql", ".fnc" ],
    "BlackList": [ ".doc", ".docx", ".xls", ".xlsx", ".txt", ".csv", ".mm", ".zip", ".~sql" ]
  },
  "DbConfig": [
    {
      "DataSource": "127.0.0.1:1521/orcl",
      "UserId": "orcl",
      "Password": "orcl"
    }
  ],
  "sqlplus": {
    "path": "C:\\APP\\instanceclient\\instantclient-basic-windows.x64-11.2.0.4.0\\instantclient_11_2\\sqlplus.exe"
  }
}
```