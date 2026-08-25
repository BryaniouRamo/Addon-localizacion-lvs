using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Ats.Utils
{
    public class EscribirArchivoLog
    {
        public static bool WriteLog(string strFileName, string strMessage)
        {
            try
            {
                string dirLog = Path.Combine("C:\\Users", Environment.UserName, "Documents\\LVS\\CargaXML\\logs");

                if (!Directory.Exists(dirLog))
                    Directory.CreateDirectory(dirLog);

                // 📌 Nombre del archivo por día
                string fileName = $"{strFileName}_{DateTime.Now:yyyy-MM-dd}.txt";
                string filePath = Path.Combine(dirLog, fileName);

                // ✍️ Escribir log
                using (FileStream objFilestream = new FileStream(filePath, FileMode.Append, FileAccess.Write))
                using (StreamWriter objStreamWriter = new StreamWriter(objFilestream))
                {
                    objStreamWriter.WriteLine(strMessage);
                }

                // 🧹 Limpiar logs antiguos
                DeleteOldLogs(dirLog, strFileName, 20);

                return true;
            }
            catch
            {
                return false;
            }
        }
        private static void DeleteOldLogs(string dirLog, string baseFileName, int daysToKeep)
        {
            try
            {
                var files = Directory.GetFiles(dirLog, $"{baseFileName}_*.txt");

                foreach (var file in files)
                {
                    DateTime creationDate = File.GetCreationTime(file);

                    if (creationDate < DateTime.Now.AddDays(-daysToKeep))
                    {
                        File.Delete(file);
                    }
                }
            }
            catch
            {
                // No hacer nada si falla (no queremos romper el proceso principal)
            }
        }

        public static bool WriteLogRet(string strFileName, string strMessage)
        {
            try
            {
                // Ruta del directorio de logs
                string dirLog = Path.Combine("C:\\Users", Environment.UserName, "Documents\\LVS\\CargaXML\\logs");

                // Crear el directorio si no existe
                if (!Directory.Exists(dirLog))
                {
                    Directory.CreateDirectory(dirLog);
                }

                // Ruta completa del archivo
                string filePath = Path.Combine(dirLog, strFileName);

                // Abrir el archivo en modo de escritura
                using (FileStream objFilestream = new FileStream(filePath, FileMode.Append, FileAccess.Write))
                using (StreamWriter objStreamWriter = new StreamWriter(objFilestream))
                {
                    objStreamWriter.WriteLine(strMessage);
                }

                return true;
            }
            catch (Exception ex)
            {
                // Puedes agregar más detalles del error aquí si lo necesitas
                return false;
            }
        }

    }
}
