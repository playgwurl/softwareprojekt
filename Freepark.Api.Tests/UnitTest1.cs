using Freepark.Api.Storage;
using Microsoft.AspNetCore.Builder;
using Microsoft.Data.Sqlite;
using System.Diagnostics;
using System.Reflection;
using Xunit;

public sealed class MeldungRepositoryTests : IDisposable
{
    private readonly string directory = Path.Combine(
        Path.GetTempPath(), "FreeparkTests", Guid.NewGuid().ToString("N"));

    private string DatabasePath => Path.Combine(directory, "test.db");

    [Fact]
    public void Saved_report_is_available_after_database_is_reopened()
    {
        var installationId = Guid.NewGuid();
        var reportId = Guid.NewGuid();

        CreateRepository(DatabasePath).Insert(reportId, installationId, 52.12, 11.62);

        var reports = CreateRepository(DatabasePath).GetByInstallation(installationId);

        Assert.Single(reports);
        Assert.Equal(reportId, reports[0].MeldungId);
    }

    [Fact]
    public async Task Saved_report_is_available_after_backend_restart()
    {
        // Use an isolated database so this restart check cannot touch local application data.
        var installationId = Guid.NewGuid();
        var reportId = Guid.NewGuid();

        CreateRepository(DatabasePath).Insert(reportId, installationId, 52.12, 11.62);

        var backendAssemblyPath = Path.Combine(
            FindRepositoryRoot(), "Backend", "bin", "Debug", "net8.0", "Freepark.Api.dll");

        await StartAndStopBackend(backendAssemblyPath, DatabasePath);
        await StartAndStopBackend(backendAssemblyPath, DatabasePath);

        var reports = CreateRepository(DatabasePath).GetByInstallation(installationId);

        Assert.Single(reports);
        Assert.Equal(reportId, reports[0].MeldungId);
    }

    [Fact]
public void Report_can_be_found_by_its_id()
{
    var repository = CreateRepository(DatabasePath);
    var reportId = Guid.NewGuid();
    var installationId = Guid.NewGuid();

    // Speichert eine Meldung in der Testdatenbank.
    var saved = repository.Insert(reportId, installationId, 52.12, 11.62);

    // Sucht die gespeicherte Meldung anhand ihrer Meldungs-ID.
    var reports = repository.GetById(reportId);

    // Prüft, dass genau die gespeicherte Meldung zurückgegeben wird.
    Assert.Single(reports);
    Assert.Equal(saved, reports[0]);
}

[Fact]
public void Unknown_report_id_returns_an_empty_list()
{
    var repository = CreateRepository(DatabasePath);

    // Speichert eine Meldung mit einer zufälligen Meldungs-ID.
    repository.Insert(Guid.NewGuid(), Guid.NewGuid(), 52.12, 11.62);

    // Sucht mit einer anderen Meldungs-ID.
    var reports = repository.GetById(Guid.NewGuid());

    // Für die unbekannte ID darf keine Meldung zurückgegeben werden.
    Assert.Empty(reports);
}

    [Fact]
    public void Duplicate_report_id_is_rejected()
    {
        var repository = CreateRepository(DatabasePath);
        var reportId = Guid.NewGuid();

        repository.Insert(reportId, Guid.NewGuid(), 52.12, 11.62);

        Assert.Throws<SqliteException>(() =>
            repository.Insert(reportId, Guid.NewGuid(), 52.13, 11.63));
    }

    [Fact]
    public void Multiple_reports_for_one_installation_can_be_retrieved()
    {
        var repository = CreateRepository(DatabasePath);
        var installationId = Guid.NewGuid();
        var firstId = Guid.NewGuid();
        var secondId = Guid.NewGuid();

        repository.Insert(firstId, installationId, 52.12, 11.62);
        repository.Insert(secondId, installationId, 52.13, 11.63);

        var reports = repository.GetByInstallation(installationId);

        Assert.Equal(2, reports.Count);
        Assert.Contains(reports, report => report.MeldungId == firstId);
        Assert.Contains(reports, report => report.MeldungId == secondId);
    }

    [Fact]
    public void Empty_ids_are_rejected()
    {
        var repository = CreateRepository(DatabasePath);

        Assert.Throws<ArgumentException>(() =>
            repository.Insert(Guid.Empty, Guid.NewGuid(), 52.12, 11.62));

        Assert.Throws<ArgumentException>(() =>
            repository.Insert(Guid.NewGuid(), Guid.Empty, 52.12, 11.62));
    }

    [Fact]
    public void Invalid_coordinates_are_rejected()
    {
        var repository = CreateRepository(DatabasePath);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            repository.Insert(Guid.NewGuid(), Guid.NewGuid(), 91, 11.62));

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            repository.Insert(Guid.NewGuid(), Guid.NewGuid(), 52.12, 181));
    }

    private static MeldungRepository CreateRepository(string databasePath)
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration["Database:Path"] = databasePath;

        var database = new SqliteDatabase(builder.Configuration, builder.Environment);
        database.Initialize();

        return new MeldungRepository(database);
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Freepark.sln")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName
            ?? throw new DirectoryNotFoundException("Could not locate the repository root.");
    }

    private static async Task StartAndStopBackend(string backendAssemblyPath, string databasePath)
    {
        var startInfo = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = FindRepositoryRoot(),
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        startInfo.ArgumentList.Add(backendAssemblyPath);
        startInfo.ArgumentList.Add("--urls");
        startInfo.ArgumentList.Add("http://127.0.0.1:0");
        startInfo.Environment["Database__Path"] = databasePath;

        using var process = new Process { StartInfo = startInfo };
        var output = new System.Text.StringBuilder();
        var started = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        process.OutputDataReceived += (_, eventArgs) =>
        {
            if (eventArgs.Data is null)
            {
                return;
            }

            lock (output)
            {
                output.AppendLine(eventArgs.Data);
            }

            if (eventArgs.Data.Contains("Application started.", StringComparison.Ordinal))
            {
                started.TrySetResult(true);
            }
        };
        process.ErrorDataReceived += (_, eventArgs) =>
        {
            if (eventArgs.Data is not null)
            {
                lock (output)
                {
                    output.AppendLine(eventArgs.Data);
                }
            }
        };

        Assert.True(process.Start(), "The backend process did not start.");
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        try
        {
            var completed = await Task.WhenAny(started.Task, process.WaitForExitAsync(), Task.Delay(TimeSpan.FromSeconds(20)));
            Assert.True(
                completed == started.Task,
                $"The backend did not start successfully. Output:{Environment.NewLine}{output}");
        }
        finally
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
                await process.WaitForExitAsync();
            }
        }
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        if (Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void Get_all_returns_an_empty_list_when_there_are_no_reports()
    {
        // Erstellt ein Repositpry mit einer leeren Testdatenbank.
        var repository = CreateRepository(DatabasePath);

        // Ruft alle Meldungen ab,
        var reports = repository.GetAll();

        // Prüft, ob die zurückgegebene Liste leer ist.
        Assert.Empty(reports);
    }

    [Fact]
    public void Get_all_returns_reports_from_different_installations()
    {
        // Erstellt 2 Meldungen von unterschiedlichen Installatonen.
        var repository = CreateRepository(DatabasePath);
        var firstId = Guid.NewGuid();
        var secondId = Guid.NewGuid();

        repository.Insert(firstId, Guid.NewGuid(), 52.12, 11.62);
        repository.Insert(secondId, Guid.NewGuid(), 52.13, 11.63);

        // Ruft alle Meldungen ohne Angabe einer Installations-ID ab.
        var reports = repository.GetAll();

        // Prüft, ob beide Meldungen zurückgegeben wurden.
        Assert.Equal(2, reports.Count);
        Assert.Contains(reports, report => report.MeldungId == firstId);
        Assert.Contains(reports, report => report.MeldungId == secondId);
    }

}