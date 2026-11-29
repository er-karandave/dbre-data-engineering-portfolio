using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETLWorkerService.DataLayer
{
    public class PushDataToDB
    {

        public string PushDataToDBMethod(List<string> fileList)
        {
            string result = string.Empty;
            foreach(var file in fileList)
            {
                               // Implement the logic to push data from the file to the database
                // For example, read the file, parse its contents, and insert into the database
                // This is a placeholder for demonstration purposes
                result += $"Data from {file} pushed to database successfully.\n";
            }
            return result;
        }
        //Basically there are 4 files so we need to dump data into four tables. So we need to create 4 methods for each table and then call those methods from PushDataToDBMethod. 
        //Each method will take the file path as input and extract the data from the file and then insert it into the corresponding table in the database.

        public string ExtractDataFromFile(string filePath)
        {
            // Implement the logic to extract data from the file
            // This is a placeholder for demonstration purposes
            return $"Data extracted from {filePath}.";
        }
    }
}
