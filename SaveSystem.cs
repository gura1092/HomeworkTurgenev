using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Дзшка
{
    internal class SaveSystem
    {
        private string directoryname;
        private string filename;

        //public SaveSystem(string directoryname, string filename) 
        //{
        //    this.directoryname = directoryname;
        //    this.filename = filename;
        //}
        //public void Save(string content)
        //{
        //    string directorypath = Path.Combine(Directory.GetCurrentDirectory() + directoryname);
        //    FileHelper.DirectoryExists(directorypath);
        //    string filepath = Path.Combine(directorypath, filename);
        //    FileHelper.FileExists(filepath);
        //    FileHelper.FileWrite(filepath, content);
        //}
        //public string[] Load()
        //{
        //    string directorypath = Path.Combine(Directory.GetCurrentDirectory() + directoryname);
        //    FileHelper.DirectoryExists(directorypath);
        //    string filepath = Path.Combine(directorypath, filename);
        //    FileHelper.FileExists(filepath);
        //    return FileHelper.FileRead(filepath);
        //}
    }
}
