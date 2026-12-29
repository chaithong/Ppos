using Ppos.Class;
using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Ppos
{
    public partial class Form_PromptPay : Form
    {
        public string amount;
        public bool exit = true;
        public Form_PromptPay()
        {
            InitializeComponent();


            button_confirm.Image = Class_Image.resizeImage(Ppos.Properties.Resources.sales, new System.Drawing.Size(70, 70));
            button_ok.Image = Class_Image.resizeImage(Ppos.Properties.Resources.edits, new System.Drawing.Size(60, 60));
            //  button_exit.Image = Class_Image.resizeImage(Ppos.Properties.Resources.exits, new Size(40, 40));

            // 
        }



        private void Form_PromptPay_Load(object sender, EventArgs e)
        {
            try
            {
                if (Form_Pay.amount_promptpay != "")
                {
                    textBox_amount.Text = Form_Pay.amount_promptpay;
                    //  button_ok_Click(sender, e);

                    this.Text += " โอนได้ไม่เกิน " + Convert.ToDouble(Form_Pay.amount_promptpay).ToString("#,##0.##") + " บาท";
                }
              //  button_ok_Click(sender, e);
                textBox_amount.Focus();
            }
            catch
            {

            }
        }

        private void button_ok_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox_amount.Text != string.Empty)
                {
                    if (double.TryParse(textBox_amount.Text, out double am))
                    {
                        if (am > 0)
                        {
                            System.Drawing.Image qr = Class_PromptPay.Generate(Convert.ToDouble(textBox_amount.Text).ToString());
                            if (qr is not null)
                            {
                                label_amount.Text = Convert.ToDouble(textBox_amount.Text).ToString("#,##0.##");
                                pictureBox_QRCode.Image = qr;
                                textBox_amount.Text = "";
                            }
                            else
                            {
                                MessageBox.Show("ไม่สามารถสร้าง QR Code ได้ !!", "ผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }

                        }

                    }

                }
            }
            catch
            {

            }
        }

        private void textBox_amount_Leave(object sender, EventArgs e)
        {
            try
            {
                textBox_amount.Focus();

            }
            catch
            {

            }
        }
        private void textBox_amount_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                System.Windows.Forms.TextBox txt = (System.Windows.Forms.TextBox)sender;

                // 1. อนุญาตให้กดตัวเลข, backspace, จุดทศนิยม (.)
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
                {
                    e.Handled = true;
                }

                // 2. อนุญาตให้มีจุดทศนิยม (.) ได้เพียงจุดเดียวเท่านั้น
                if ((e.KeyChar == '.'))
                {
                    if (txt.Text.IndexOf('.') > -1 || txt.SelectionStart == 0)
                    {
                        e.Handled = true;
                    }

                }

                // 4. จำกัดตัวเลขหลังจุดทศนิยมไม่เกิน 2 ตำแหน่ง
                if (char.IsDigit(e.KeyChar))
                {
                    int dotIndex = txt.Text.IndexOf('.');

                    // ตรวจสอบว่ามีจุดทศนิยมแล้ว และเคอร์เซอร์อยู่หลังจุดทศนิยมหรือไม่
                    if (dotIndex > -1 && txt.SelectionStart > dotIndex)
                    {
                        // แยกข้อความหลังจุดทศนิยมมานับจำนวนหลัก โดยตัดข้อความที่ถูกคลุมดำเลือก (Selection) ออกก่อน
                        string postDotText = txt.Text.Substring(dotIndex + 1);

                        // ลบจำนวนตัวอักษรที่กำลังถูกไฮไลท์เลือกอยู่ เพราะผู้ใช้สามารถพิมพ์ทับได้
                        int selectedLengthAfterDot = Math.Max(0, txt.SelectionStart + txt.SelectionLength - (dotIndex + 1))
                                                     - Math.Max(0, txt.SelectionStart - (dotIndex + 1));

                        if ((postDotText.Length - selectedLengthAfterDot) >= 2)
                        {
                            e.Handled = true;
                        }
                    }
                    /* else if (dotIndex == -1)
                     {
                         if (txt.TextLength >= 5) // ไม่เกิน 5 หลัก
                         {
                             e.Handled = true;
                         }
                     }*/
                }
            }
            catch
            {

            }
        }
        private void keypad_click(object sender, EventArgs e)
        {
            try
            {
                Button button = (Button)sender;
                if (button.Name == "button_delete")
                {
                    SendKeys.Send("{BACKSPACE}");
                }
                else
                {
                    SendKeys.Send(button.Text);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_confirm_Click(object sender, EventArgs e)
        {
            try
            {
                if (label_amount.Text != string.Empty)
                {
                    amount = label_amount.Text;
                    exit = false;
                    this.Close();
                }

            }
            catch
            {

            }
        }

        private void textBox_amount_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    if (textBox_amount.Text != string.Empty)
                    {
                        button_ok_Click(sender, e);
                    }
                    else
                    {
                        button_confirm_Click(sender, e);
                    }

                }
                else if (e.KeyCode == Keys.Escape)
                {
                    this.Close();
                }
            }
            catch
            {

            }
        }
        private void button_enter(object sender, EventArgs e)
        {
            try
            {
                Button button = (Button)sender;
                // button.ForeColor = Color.Black;
                button.Font = new Font(button.Font.FontFamily, button.Font.Size + 3, button.Font.Style);
            }
            catch
            {

            }
        }

        private void button_leave(object sender, EventArgs e)
        {
            try
            {
                Button button = (Button)sender;
                //  button.ForeColor = Color.Gray;
                button.Font = new Font(button.Font.FontFamily, button.Font.Size - 3, button.Font.Style);
            }
            catch
            {

            }
        }

        private void Form_PromptPay_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (e.CloseReason == CloseReason.UserClosing)
                {

                }
            }
            catch
            {

            }
        }

        private void textBox_amount_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToDouble(textBox_amount.Text) > Convert.ToDouble(Form_Pay.amount_promptpay))
                {
                    textBox_amount.Text = Form_Pay.amount_promptpay;
                    textBox_amount.SelectionStart = textBox_amount.TextLength;
                }
            }
            catch
            {

            }
        }

        private void label_amount_Click(object sender, EventArgs e)
        {
            try
            {
                // ตรวจสอบว่ามีรูปภาพอยู่ใน PictureBox หรือไม่
                if (pictureBox_QRCode.Image != null)
                {
                    QuestPDF.Settings.License = LicenseType.Community;

                    string fontRegularPath = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "Font", "Sarabun-Regular.ttf");
                    string fontBoldPath = System.IO.Path.Combine(System.Windows.Forms.Application.StartupPath, "Font", "Sarabun-Bold.ttf");

                    if (File.Exists(fontRegularPath)) FontManager.RegisterFontFromFile(fontRegularPath);
                    if (File.Exists(fontBoldPath)) FontManager.RegisterFontFromFile(fontBoldPath);



                    // 2. เปิด SaveFileDialog ให้ผู้ใช้เลือก Path ที่ต้องการบันทึก
                    using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                    {
                        saveFileDialog.Filter = "PDF Files (*.pdf)|*.pdf";
                        saveFileDialog.Title = "บันทึกไฟล์ PDF";
                        saveFileDialog.FileName = "Document_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";



                        try
                        {
                            // 3. แปลงรูปภาพจาก PictureBox เป็น byte[]
                            byte[] imageBytes = ImageToByteArray(pictureBox_QRCode.Image);

                            // 4. สร้างโครงสร้าง PDF ด้วย QuestPDF
                            Document.Create(container =>
                            {
                                container.Page(page =>
                                {
                                    page.ContinuousSize(Class_Parameter.inv_width, Unit.Millimetre);
                                    page.Margin(Class_Parameter.inv_margin, Unit.Millimetre);
                                    page.DefaultTextStyle(x => x.FontFamily("Sarabun").FontSize(9));

                                    // ส่วนหัวกระดาษ (ถ้าต้องการ)
                                    page.Header().AlignCenter()
                                        .Text("ยอดเงิน "+ label_amount.Text +" บาท")
                                        .Bold().FontSize(20);

                                    // ส่วนเนื้อหา (ใส่รูปภาพ)
                                    page.Content()
                                        .PaddingVertical(1, Unit.Millimetre)
                                        .Column(col =>
                                        {
                                            // ใส่รูปภาพและปรับขนาดให้พอดีกับความกว้างหน้ากระดาษ
                                            col.Item().Image(imageBytes).FitWidth();
                                        });

                                    // ส่วนท้ายกระดาษ
                                    /* page.Footer()
                                         .AlignCenter()
                                         .Text(x =>
                                         {
                                             x.Span("หน้า ");
                                             x.CurrentPageNumber();
                                         });*/
                                });
                            })
                            .GeneratePdf(Path.Combine(Form_Login.invoice_path, "QRCode.pdf")); // 5. บันทึกไฟล์ตาม Path ที่เลือก

                            if (Class_Parameter.inv_print_name != string.Empty && Class_Parameter.inv_print_name != Class_Parameter.inv_not_print && pictureBox_QRCode.Image != null)
                            {
                                label_amount.Enabled = false;
                                Class_Invoice.PrintPdfFile(Path.Combine(Form_Login.invoice_path, "QRCode.pdf"), Class_Parameter.inv_print_name);
                                label_amount.Enabled = true;
                            }

                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                    }
                }
            }
            catch
            {

            }
        }
        // ฟังก์ชันเสริมสำหรับแปลง System.Drawing.Image เป็น byte[]
        private byte[] ImageToByteArray(System.Drawing.Image image)
        {
            using (var ms = new MemoryStream())
            {
                // บันทึกเป็น PNG เพื่อรักษาคุณภาพและความโปร่งใส (ถ้ามี)
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private void label_amount_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                System.Windows.Forms.Label label = (System.Windows.Forms.Label)sender;

                label.Font = new System.Drawing.Font(label.Font.FontFamily, label.Font.Size + 2, label.Font.Style);
            }
            catch
            {

            }
        }

        private void label_amount_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                System.Windows.Forms.Label label = (System.Windows.Forms.Label)sender;

                label.Font = new System.Drawing.Font(label.Font.FontFamily, label.Font.Size - 2, label.Font.Style);
            }
            catch
            {

            }
        }
    }
}
