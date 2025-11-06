using System;
using System.IO;

public class DatabaseBackup
{
    private const string DatabaseFileName = "transactions.db";
    private const string BackupFolder = "backups";
    
    public static string CreateBackup()
    {
        if (!File.Exists(DatabaseFileName))
        {
            // No database file exists yet, so no backup needed
            return null;
        }
        
        // Create backups folder if it doesn't exist
        if (!Directory.Exists(BackupFolder))
        {
            Directory.CreateDirectory(BackupFolder);
        }
        
        // Generate timestamped backup filename
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var backupFileName = $"transactions_backup_{timestamp}.db";
        var backupPath = Path.Combine(BackupFolder, backupFileName);
        
        // Copy the database file
        File.Copy(DatabaseFileName, backupPath, overwrite: true);
        
        return backupPath;
    }
    
    public static bool RestoreFromBackup(string backupPath)
    {
        if (!File.Exists(backupPath))
        {
            return false;
        }
        
        try
        {
            // Close any existing connections by ensuring the database file is accessible
            // SQLite allows overwriting when no connections are open
            if (File.Exists(DatabaseFileName))
            {
                File.Delete(DatabaseFileName);
            }
            
            File.Copy(backupPath, DatabaseFileName, overwrite: true);
            return true;
        }
        catch
        {
            return false;
        }
    }
    
    public static void ListBackups()
    {
        if (!Directory.Exists(BackupFolder))
        {
            Console.WriteLine("No backups folder found.");
            return;
        }
        
        var backupFiles = Directory.GetFiles(BackupFolder, "transactions_backup_*.db");
        
        if (backupFiles.Length == 0)
        {
            Console.WriteLine("No backups found.");
            return;
        }
        
        Console.WriteLine("Available backups:");
        foreach (var backup in backupFiles)
        {
            var fileInfo = new FileInfo(backup);
            Console.WriteLine($"  {Path.GetFileName(backup)} - {fileInfo.Length / 1024.0:F2} KB - {fileInfo.CreationTime:yyyy-MM-dd HH:mm:ss}");
        }
    }
}

