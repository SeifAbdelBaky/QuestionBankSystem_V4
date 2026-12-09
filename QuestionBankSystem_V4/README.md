# Question Bank System

## 1. Project Name

**Question Bank System** – a C# Windows Forms desktop application with SQL Server storage and an integrated TCP server/client module.

## 2. Brief Project Description

Question Bank System helps instructors manage a question bank and helps students take quizzes. The application supports two account roles:

- **Instructor:** add, view, search, filter, update, and delete questions; view question statistics; run the TCP question server.
- **Student:** connect to the question server to retrieve questions by subject and difficulty, take quizzes, and view quiz results.

The project also includes a Lab 11 background-processing demonstration and the TCP networking features developed for Labs 12 and 13.

## 3. Requirements

- Windows 10 or Windows 11.
- Visual Studio 2022 or later with the **.NET desktop development** workload and the .NET 10 Windows Desktop targeting pack/SDK.
- SQL Server Express (the default connection string targets `localhost\\SQLEXPRESS`).
- SQL Server Management Studio (SSMS), or another tool that can execute the supplied SQL script.
- Network access between the instructor/server computer and student/client computers when they are on separate machines.

The project targets `net10.0-windows`. The existing `Microsoft.Data.SqlClient` NuGet package is used for ADO.NET database access. No additional networking or multithreading package is required.

## 4. Build and Run the Project

### Using Visual Studio

1. Extract the project ZIP to a folder on the Windows computer.
2. Open `QuestionBankSystem.slnx` in Visual Studio.
3. Wait for Visual Studio to restore the existing NuGet dependency (`Microsoft.Data.SqlClient`).
4. Complete the database setup in the next section before signing in or registering users.
5. Select **Build → Build Solution** (or **Rebuild Solution**).
6. Press **F5** or click the Start button to run the application.
7. The application opens the Login form. Use **Register** to create an account, then sign in.

### Using the .NET CLI (optional)

Run these commands from the folder containing `QuestionBankSystem.slnx`:

```powershell
dotnet restore .\QuestionBankSystem\QuestionBankSystem.csproj
dotnet build .\QuestionBankSystem\QuestionBankSystem.csproj
```

Run the application on Windows with:

```powershell
dotnet run --project .\QuestionBankSystem\QuestionBankSystem.csproj
```

## 5. Database Setup

The application uses SQL Server database **`QuestionBankSystemDB`** and Windows Integrated Security.

1. Install and start SQL Server Express. The default instance expected by the project is `localhost\\SQLEXPRESS`.
2. Open SQL Server Management Studio and connect to `localhost\\SQLEXPRESS` using Windows Authentication.
3. Open and execute the script:

   `QuestionBankSystem/Database/QuestionBankSystemDB.sql`

4. The script creates the `QuestionBankSystemDB` database and these tables if they do not already exist:
   - `Users`
   - `Questions`
   - `QuizAttempts`
   - `QuizAnswers`
5. The script inserts three sample questions only if the `Questions` table is empty. It does not create a user account.
6. Start the application and choose **Register** to create an account.
   - Select **Student** to create a student account.
   - Select **Instructor** to create an instructor account and enter the instructor registration code: `QBS2026`.
7. Sign in with the account you created.

### Database connection string

The current connection string is in `QuestionBankSystem/DatabaseHelper.cs`:

```csharp
Server=localhost\\SQLEXPRESS;Database=QuestionBankSystemDB;Integrated Security=True;TrustServerCertificate=True;
```

If SQL Server is installed under a different instance name, update the `Server` value in `DatabaseHelper.cs` to match that SQL Server instance. The Windows account running the application must have permission to access the database.

## 6. Starting the TCP Server (Instructor)

The TCP server is started from an account whose role is **Instructor**.

1. Run the application and sign in as an instructor.
2. On the Instructor Dashboard, click **Question Bank TCP Server** (the button text may include the Labs 12–13 label).
3. The server window uses port **5050** by default.
4. Confirm the port is available, then click **Start Server**.
5. The status should display `Listening on port 5050`. Keep this window open while students connect.
6. The server reads matching questions from the SQL Server `Questions` table and sends the question text and four choices to connected clients. It does not send the correct answer to the student client.

To stop the server, click **Stop Server** or close the server window. The server closes its client connections during shutdown.

## 7. Connecting the TCP Client (Student)

The TCP client is started from an account whose role is **Student**.

1. Run another instance of the application (or run it on a student computer).
2. Sign in as a student.
3. On the Student Dashboard, click **Connect to Question Bank**.
4. In **Server IP / Host**, enter the server address (see the next section).
5. Set the **Port** to the same port used by the server (`5050` by default).
6. Click **Connect** and wait for the status to show `Connected`.
7. Select a **Subject** and **Difficulty**, then click **Get Questions**.
8. The received questions and choices appear in the results list.
9. Click **Disconnect** when finished.

Multiple student clients can connect to the server at the same time. To test this, leave the first client connected, open another client instance, connect it to the same server and port, and request questions. Disconnecting one client should not terminate the other client's connection.

## 8. Required IP Address and Port Configuration

- **Default TCP port:** `5050`. The server and every client must use the same port.
- **Client and server on the same computer:** enter `127.0.0.1` in the client Host field.
- **Client on another computer on the same LAN:** enter the instructor/server computer's LAN IPv4 address (for example, `192.168.1.20`). Find it on the server computer with `ipconfig` in Command Prompt and use the IPv4 address of the active network adapter.
- The server listens on `IPAddress.Any`, so it accepts connections addressed to the server computer's available network interfaces.
- For connections between different computers, both computers must be on a network that can reach each other. Allow inbound TCP traffic for the selected port (default `5050`) through Windows Firewall on the server computer. Do not use `127.0.0.1` from a different computer; that address always refers to the local computer.
- If port `5050` is already in use, select another available port in the server window and enter that same port in each client.

## 9. Implemented Multithreading and Asynchronous Programming Features 

The **Background Tasks** window demonstrates the following:

- `Thread` and `Task.Run()` for work performed away from the WinForms UI thread.
- `async` / `await` in event handlers so the UI can remain responsive during background work.
- `Progress<T>` / `IProgress<T>` to report progress to a `ProgressBar` and status label. The Statistics form reports milestone progress around the statistics query and total-count query; it does not pretend to report row-by-row SQL execution progress.
- `CancellationTokenSource` and `CancellationToken` for cooperative cancellation; the Background Tasks worker checks the token and exits when cancellation is requested.
- `lock` to protect a shared counter from concurrent updates.
- A race-condition demonstration that compares an unsynchronized shared counter with a counter protected by `lock`.
- An intentional three-second `Thread.Sleep` UI-freeze demonstration to show why blocking work should not be performed on the UI thread. This is a teaching demonstration, not the pattern used for normal background processing.
- The Statistics form loads data using `Task.Run` and reports milestone progress. Cancellation is checked before and after each synchronous database operation; it cannot interrupt a SQL command that is already executing.

## 10. Implemented Network Application Features 

The network module is integrated with the Question Bank System rather than being a separate chat application.

- **TCP server:** uses `TcpListener`, starts listening on the selected port, and accepts incoming clients asynchronously with `AcceptTcpClientAsync()`.
- **TCP client:** uses `TcpClient` and `ConnectAsync()` to connect to the instructor/server computer.
- **Data transfer:** uses `NetworkStream`, asynchronous read/write operations, byte arrays, and UTF-8 encoding.
- **Application protocol:** the student client sends a subject/difficulty question request. The server queries the existing `Questions` table and returns the matching question text and four choices. The correct answer is not sent to the client.
- **Message framing:** messages are newline-terminated so the receiver can identify the end of each request/response line.
- **Continuous receiving:** the client runs an asynchronous receive loop while connected.
- **Multiple clients:** the server handles each accepted client independently, allowing simultaneous student connections.
- **Shared-state synchronization:** the server protects its shared connected-client collection with `lock`.
- **Thread-safe UI updates:** asynchronous server/client activity is reflected in WinForms controls using `InvokeRequired` and `BeginInvoke` where needed.
- **Disconnect and cleanup:** clients can disconnect; stopping or closing the server cancels the listening operation and closes connected clients. Network and I/O exceptions are handled in the server/client code.

## 11. Troubleshooting

- **Cannot connect to SQL Server:** confirm the SQL Server Express service is running, the instance name matches the connection string, and the Windows account has database access. Confirm the SQL script was executed successfully.
- **Login or registration shows a database error:** check the SQL Server connection and confirm `QuestionBankSystemDB` and its tables exist.
- **Client cannot connect:** confirm the server is running and shows `Listening`, the client uses the same port, and the host/IP is correct. For another computer, check network reachability and the server's Windows Firewall inbound rule.
- **Address already in use:** choose another free port on the server and enter the same port on the client.
- **Build cannot overwrite the EXE:** close running instances of `QuestionBankSystem` before rebuilding. A running process can lock the executable file.

## 12. Existing Question Bank Features

The project retains the original desktop application features, including account registration/login and role-based dashboards, question management (CRUD), search/filter, student quizzes, result recording, and question statistics, backed by ADO.NET and SQL Server.
