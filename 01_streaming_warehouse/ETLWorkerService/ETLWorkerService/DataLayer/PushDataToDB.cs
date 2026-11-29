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
    }
}
