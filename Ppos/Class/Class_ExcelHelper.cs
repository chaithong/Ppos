using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace Ppos.Class
{
    internal class Class_ExcelHelper
    {
        /// <summary>
        /// แสดง MessageBox ถามผู้ใช้และเปิดไฟล์ Excel หากกด Yes
        /// </summary>
        /// <param name="filePath">Path เต็มของไฟล์ที่บันทึก</param>
        /// <param name="customMessage">ข้อความแจ้งเตือน (ถ้าไม่ใส่จะใช้ค่าเริ่มต้น)</param>
        public static void AskAndOpenExcel(string filePath, string customMessage = "บันทึกไฟล์เรียบร้อยแล้ว คุณต้องการเปิดไฟล์ Excel ทันทีหรือไม่?")
        {
            // ตรวจสอบก่อนว่ามีไฟล์อยู่จริงไหม
            if (!File.Exists(filePath))
            {
                MessageBox.Show("ไม่พบไฟล์ที่ระบุ: " + filePath, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult result = MessageBox.Show(
                customMessage,
                "บันทึกสำเร็จ",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = filePath,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ไม่สามารถเปิดไฟล์ได้: " + ex.Message, "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
