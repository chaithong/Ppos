using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Ppos.Class
{
    internal class Class_FileHelper
    {
        public static string GetUniqueFilePath(string folderPath, string fileName)
        {
            // รวม Path โฟลเดอร์กับชื่อไฟล์เริ่มต้น
            string fullPath = Path.Combine(folderPath, fileName);

            // แยกชื่อไฟล์ (ไม่เอานามสกุล) และนามสกุลไฟล์ออกจากกัน
            string fileNameOnly = Path.GetFileNameWithoutExtension(fullPath);
            string extension = Path.GetExtension(fullPath);

            int count = 1;

            // วนลูปเช็กว่ามีไฟล์ชื่อนี้อยู่แล้วหรือไม่ ถ้ามีให้เติมเลขต่อท้ายไปเรื่อยๆ
            while (File.Exists(fullPath))
            {
                // รูปแบบชื่อใหม่ เช่น "data (1).txt" หรือเปลี่ยนเป็น $"_{count}" ตามต้องการ
                string newFileName = $"{fileNameOnly} ({count}){extension}";
                fullPath = Path.Combine(folderPath, newFileName);
                count++;
            }

            return fullPath;
        }
    }
}
