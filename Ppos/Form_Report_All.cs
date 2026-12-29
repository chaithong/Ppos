using Microsoft.Office.Interop.Excel;
using Ppos.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography.Pkcs;
using System.Text;
using System.Windows.Forms;
using System.Windows.Shapes;
using YourProjectNamespace;
using ZXing;
using Excel = Microsoft.Office.Interop.Excel;

namespace Ppos
{
    public partial class Form_Report_All : Form
    {
        string set_item_total, set_small_barcode = "";
        string path_load;
        int set_search = 5, count_set_search = 0;
        int set_trans = 5, count_set_trans = 0;
        System.Data.DataTable dt_trans, dt_report;
        string sort = "desc";
        int Limit = 20, Limit_trans = 0; // จำนวนแสดงผล
        DateTime currentDate_from = DateTime.Now, currentDate_to = DateTime.Now;
        BackgroundWorker worker_trans, worker_excel;
        public Form_Report_All()
        {
            InitializeComponent();
            try
            {
                this.DoubleBuffered = true;

                // เรียกใช้งานจาก Class คอนโทรลจะอยู่ตรงกลางและเลื่อน Scroll ได้ทันที
                ControlHelper.SetupCenterWithScroll(panel_detail, tableLayoutPanel_back_detail);
                // เรียกใช้ Class ส่วนกลาง แล้วส่ง Panel ของ Form นี้เข้าไป
                Class_Scroll_Panel.EnableDragScroll(panel_detail);

                dataGridView_trans.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(dataGridView_trans, true, null);

                foreach (DataGridViewColumn column in dataGridView_trans.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
                new Class_TouchGrid(dataGridView_trans);

                dataGridView_trans.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
                dataGridView_trans.EnableHeadersVisualStyles = false;

                // เพิ่ม Code นี้ใน Constructor หรือ Form_Load เพื่อผูก Event
                // dataGridView_trans.MouseWheel += new MouseEventHandler(dataGridView_trans_MouseWheel!);

                button_excel.Image = Class_Image.resizeImage(Ppos.Properties.Resources.Excel, new Size(40, 40));
                label_date_from.Text = DateTime.Now.ToString("dd/MM/yyyy");
                label_date_to.Text = DateTime.Now.ToString("dd/MM/yyyy");
                // ค้นหาภาพ
                if (System.IO.File.Exists(Form_Login.logo_path + @"\Logo.Png"))
                {
                    using (FileStream bitmapFile = new FileStream(Form_Login.logo_path + @"\Logo.Png", FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        pictureBox_store.Image = new Bitmap(bitmapFile);

                    }
                }
            }
            catch
            {

            }
        }
        private void dataGridView_trans_MouseWheel(object sender, MouseEventArgs e)
        {
            // ตรวจสอบว่ามีข้อมูลใน DataGridView หรือไม่
            if (dataGridView_trans.RowCount == 0) return;

            // ดึงค่าดัชนีแถวปัจจุบันที่แสดงอยู่บนสุด
            int currentIndex = dataGridView_trans.FirstDisplayedScrollingRowIndex;
            if (currentIndex < 0) currentIndex = 0;

            // e.Delta > 0 คือหมุนขึ้น (เลื่อนบรรทัดขึ้น), e.Delta < 0 คือหมุนลง (เลื่อนบรรทัดลง)
            int scrollLines = 1; // จำนวนแถวที่ต้องการให้เลื่อนต่อการหมุน 1 กริ๊ก
            int newIndex = currentIndex + (e.Delta > 0 ? -scrollLines : scrollLines);

            // ตรวจสอบไม่ให้ดัชนีหลุดขอบบนและขอบล่างของตาราง
            if (newIndex < 0)
            {
                newIndex = 0;
            }
            else if (newIndex >= dataGridView_trans.RowCount)
            {
                newIndex = dataGridView_trans.RowCount - 1;
            }

            // สั่งให้ตารางเลื่อนไปยังแถวที่คำนวณได้
            dataGridView_trans.FirstDisplayedScrollingRowIndex = newIndex;
        }

        private void Form_Report_All_Load(object sender, EventArgs e)
        {
            try
            {
                Search();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_back_date_Click(object sender, EventArgs e)
        {
            try
            {
                System.Windows.Forms.Button button = (System.Windows.Forms.Button)sender;
                if (button.Name == "button_back_date_from")
                {
                    currentDate_from = currentDate_from.AddDays(-1); // บวกเพิ่ม 1 วัน
                    label_date_from.Text = currentDate_from.ToString("dd/MM/yyyy");
                }
                else
                {
                    currentDate_to = currentDate_to.AddDays(-1); // ลบ 1 วัน
                    label_date_to.Text = currentDate_to.ToString("dd/MM/yyyy");
                }

                count_set_trans = 0;
                if (!timer_date.Enabled)
                {
                    timer_date.Start();
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button_next_date_Click(object sender, EventArgs e)
        {
            try
            {
                System.Windows.Forms.Button button = (System.Windows.Forms.Button)sender;
                if (button.Name == "button_next_date_from")
                {
                    currentDate_from = currentDate_from.AddDays(1); // บวกเพิ่ม 1 วัน
                    label_date_from.Text = currentDate_from.ToString("dd/MM/yyyy");
                }
                else
                {
                    currentDate_to = currentDate_to.AddDays(1); // บวกเพิ่ม 1 วัน
                    label_date_to.Text = currentDate_to.ToString("dd/MM/yyyy");
                }

                count_set_trans = 0;

                if (!timer_date.Enabled)
                {
                    timer_date.Start();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Search()
        {
            try
            {
                using (SQLiteConnection con_sqlite = new SQLiteConnection(Form_Login.sqlite_path))
                {
                    con_sqlite.Open();
                    using (SQLiteCommand cmd_sqlite = new SQLiteCommand(con_sqlite))
                    {
                        cmd_sqlite.CommandText = @"SELECT count(case when ih.status = 'C' then 1 end) as trx_no_sale,
coalesce(round(sum(case when ih.status = 'C' then ih.price_sum else 0 end),2),0) as price_sum,
count(case when ih.discount_promotion > 0 and ih.status = 'C' then 1 end) as count_dis_pro,
coalesce(round(sum(case when ih.status = 'C' then ih.discount_promotion else 0 end),2),0) as dis_pro,
count(case when ih.discount_member > 0 and ih.status = 'C' then 1 end) as count_dis_member,
coalesce(round(sum(case when ih.status = 'C' then ih.discount_member else 0 end),2),0) as dis_member,
count(case when ih.discount_custom > 0 and ih.status = 'C' then 1 end) as count_dis_custom,
coalesce(round(sum(case when ih.status = 'C' then ih.discount_custom else 0 end),2),0) as dis_custom,
count(case when ih.discount_point > 0 and ih.status = 'C' then 1 end) as count_dis_point,
coalesce(round(sum(case when ih.status = 'C' then ih.discount_point else 0 end),2),0) as dis_point,
count(case when ih.discount_round > 0 and ih.status = 'C' then 1 end) as count_dis_round,
coalesce(round(sum(case when ih.status = 'C' then ih.discount_round else 0 end),2),0) as dis_round,
coalesce(round(sum(case when ih.status = 'C' then ih.price_net else 0 end),2),0) as price_net,
count(case when ih.pay_cash > 0 and ih.status = 'C' then 1 end) as count_cash,
coalesce(round(sum(case when ih.status = 'C' then ih.pay_cash else 0 end)),0) as cash,
count(case when ih.pay_transfer > 0 and ih.status = 'C' then 1 end) as count_transfer,
coalesce(round(sum(case when ih.status = 'C' then ih.pay_transfer else 0 end)),0) as transfer,
count(case when ih.change > 0 and ih.status = 'C' then 1 end) as count_change,
coalesce(round(sum(case when ih.status = 'C' then ih.change else 0 end)),0) as change,
count(case when ih.status = 'V' then 1 end) as trx_no_void,
coalesce(round(sum(case when ih.status = 'V' then ih.price_net else 0 end),2),0) as price_net_void
from Invoice_Head ih 
where date(ih.created_date) between '" + currentDate_from.ToString("yyyy-MM-dd") + @"' and '" + currentDate_to.ToString("yyyy-MM-dd") + @"' ";
                        using (var er = cmd_sqlite.ExecuteReader())
                        {
                            dt_trans = new System.Data.DataTable();
                            dt_trans.Load(er);

                            label_price_net_head.Text = "รายได้สุทธิ : " + Convert.ToDouble(dt_trans.Rows[0]["price_net"]).ToString("#,##0") + " บาท";

                            label_price_sum.Text = Convert.ToDouble(dt_trans.Rows[0]["price_sum"]).ToString("#,##0.##");
                            label_dis_pro.Text = Convert.ToDouble(dt_trans.Rows[0]["dis_pro"]).ToString("#,##0.##");
                            label_dis_member.Text = Convert.ToDouble(dt_trans.Rows[0]["dis_member"]).ToString("#,##0.##");
                            label_dis_custom.Text = Convert.ToDouble(dt_trans.Rows[0]["dis_custom"]).ToString("#,##0.##");
                            label_dis_point.Text = Convert.ToDouble(dt_trans.Rows[0]["dis_point"]).ToString("#,##0.##");
                            label_dis_round.Text = Convert.ToDouble(dt_trans.Rows[0]["dis_round"]).ToString("#,##0.##");
                            label_price_net.Text = Convert.ToDouble(dt_trans.Rows[0]["price_net"]).ToString("#,##0.##");
                            label_transfer.Text = Convert.ToDouble(dt_trans.Rows[0]["transfer"]).ToString("#,##0.##");
                            label_cash.Text = Convert.ToDouble(dt_trans.Rows[0]["cash"]).ToString("#,##0.##");

                            label_trx_no_sale.Text = Convert.ToDouble(dt_trans.Rows[0]["trx_no_sale"]).ToString("#,##0");
                            label_count_dis_pro.Text = Convert.ToDouble(dt_trans.Rows[0]["count_dis_pro"]).ToString("#,##0");
                            label_count_dis_member.Text = Convert.ToDouble(dt_trans.Rows[0]["count_dis_member"]).ToString("#,##0");
                            label_count_dis_custom.Text = Convert.ToDouble(dt_trans.Rows[0]["count_dis_custom"]).ToString("#,##0");
                            label_count_dis_point.Text = Convert.ToDouble(dt_trans.Rows[0]["count_dis_point"]).ToString("#,##0");
                            label_count_dis_round.Text = Convert.ToDouble(dt_trans.Rows[0]["count_dis_round"]).ToString("#,##0");
                            label_trx_no_void.Text = Convert.ToDouble(dt_trans.Rows[0]["trx_no_void"]).ToString("#,##0");
                            label_price_net_void.Text = Convert.ToDouble(dt_trans.Rows[0]["price_net_void"]).ToString("#,##0.##");
                        }
                        if (Convert.ToDouble(dt_trans.Rows[0]["price_net"]) > 0)
                        {
                            button_excel.Visible = true;
                        }
                        else
                        {
                            button_excel.Visible = false;
                        }
                        cmd_sqlite.CommandText = @"SELECT 
count(distinct case when ib.void = false then ib.item_code end) as item_sale,
coalesce(round(sum(case when ib.void = false then ib.item_qty * ib.qty_small else 0 end),3),0) as qty_item_sale,
count(distinct case when ib.void = false and ib.discount_promotion > 0 then ib.item_code end) as item_dis_pro,
coalesce(round(sum(case when ib.void = false and ib.discount_promotion > 0 then ib.item_qty * ib.qty_small else 0 end),3),0) as qty_dis_pro,
count(distinct case when ib.void = false and ib.discount_member > 0 then ib.item_code end) as item_dis_member,
coalesce(round(sum(case when ib.void = false and ib.discount_member > 0 then ib.item_qty * ib.qty_small else 0 end),3),0) as qty_dis_member,
count(distinct case when ib.void = false and ib.discount_custom > 0 then ib.item_code end) as item_dis_custom,
coalesce(round(sum(case when ib.void = false and ib.discount_custom > 0 then ib.item_qty * ib.qty_small else 0 end),3),0) as qty_dis_custom,
count(distinct case when ib.void = false and ib.discount_point > 0 then ib.item_code end) as item_dis_point,
coalesce(round(sum(case when ib.void = false and ib.discount_point > 0 then ib.item_qty * ib.qty_small else 0 end),3),0) as qty_dis_point,
count(distinct case when ib.void = false and ib.discount_round > 0 then ib.item_code end) as item_dis_round,
coalesce(round(sum(case when ib.void = false and ib.discount_round > 0 then ib.item_qty * ib.qty_small else 0 end),3),0) as qty_dis_round,
count(distinct case when ib.void = true then ib.item_code end) as item_void,
coalesce(round(sum(case when ib.void = true then ib.item_qty * ib.qty_small else 0 end),3),0) as qty_item_void
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no 
where ih.status = 'C'
and date(ih.created_date) between '" + currentDate_from.ToString("yyyy-MM-dd") + @"' and '" + currentDate_to.ToString("yyyy-MM-dd") + @"' ";
                        using (var er = cmd_sqlite.ExecuteReader())
                        {
                            dt_trans = new System.Data.DataTable();
                            dt_trans.Load(er);

                            label_item_sale.Text = Convert.ToDouble(dt_trans.Rows[0]["item_sale"]).ToString("#,##0.###");
                            label_item_dis_pro.Text = Convert.ToDouble(dt_trans.Rows[0]["item_dis_pro"]).ToString("#,##0.###");
                            label_item_dis_member.Text = Convert.ToDouble(dt_trans.Rows[0]["item_dis_member"]).ToString("#,##0.###");
                            label_item_dis_custom.Text = Convert.ToDouble(dt_trans.Rows[0]["item_dis_custom"]).ToString("#,##0.###");
                            label_item_dis_point.Text = Convert.ToDouble(dt_trans.Rows[0]["item_dis_point"]).ToString("#,##0.###");
                            label_item_dis_round.Text = Convert.ToDouble(dt_trans.Rows[0]["item_dis_round"]).ToString("#,##0.###");
                            label_item_void.Text = Convert.ToDouble(dt_trans.Rows[0]["item_void"]).ToString("#,##0.###");

                            label_qty_item_sale.Text = Convert.ToDouble(dt_trans.Rows[0]["qty_item_sale"]).ToString("#,##0.###");
                            label_qty_dis_pro.Text = Convert.ToDouble(dt_trans.Rows[0]["qty_dis_pro"]).ToString("#,##0.###");
                            label_qty_dis_member.Text = Convert.ToDouble(dt_trans.Rows[0]["qty_dis_member"]).ToString("#,##0.###");
                            label_qty_dis_custom.Text = Convert.ToDouble(dt_trans.Rows[0]["qty_dis_custom"]).ToString("#,##0.###");
                            label_qty_dis_point.Text = Convert.ToDouble(dt_trans.Rows[0]["qty_dis_point"]).ToString("#,##0.###");
                            label_qty_dis_round.Text = Convert.ToDouble(dt_trans.Rows[0]["qty_dis_round"]).ToString("#,##0.###");
                            label_qty_item_void.Text = Convert.ToDouble(dt_trans.Rows[0]["qty_item_void"]).ToString("#,##0.###");

                        }
                        cmd_sqlite.CommandText = script_detail();
                        using (var er = cmd_sqlite.ExecuteReader())
                        {
                            dt_trans = new System.Data.DataTable();
                            dt_trans.Load(er);
                            dataGridView_trans.Rows.Clear();
                            string qty = "", price = "";

                            for (int i = 0; i < dt_trans.Rows.Count; i++)
                            {
                                if (dt_trans.Rows[i]["qty"] is not null && dt_trans.Rows[i]["qty"].ToString() != "")
                                {
                                    qty = Convert.ToDouble(dt_trans.Rows[i]["qty"]).ToString("#,##0.###");
                                }
                                else
                                {
                                    qty = "";
                                }
                                if (dt_trans.Rows[i]["price"] is not null && dt_trans.Rows[i]["price"].ToString() != "")
                                {
                                    price = Convert.ToDouble(dt_trans.Rows[i]["price"]).ToString("#,##0.##");
                                }
                                else
                                {
                                    price = "";
                                }
                                dataGridView_trans.Rows.Add("",
                                    dt_trans.Rows[i]["title"].ToString()! + " :",
                                    dt_trans.Rows[i]["name"].ToString()!,
                                    qty,
                                    price,
                                    "");
                            }
                            dataGridView_trans.ClearSelection();
                            customGroupBox5.Height = dataGridView_trans.Height+70;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void timer_date_Tick(object sender, EventArgs e)
        {
            try
            {
                count_set_trans++;
                if (count_set_trans >= set_trans)
                {
                    count_set_trans = 0;
                    timer_date.Stop();

                    Search();

                }
            }
            catch (Exception ex)
            {
                timer_date.Stop();
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void label_MouseEnter(object sender, EventArgs e)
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
        private void label_MouseLeave(object sender, EventArgs e)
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
        private void dataGridView_trans_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                // ตรวจสอบว่าเมาส์ชี้อยู่ในแถวที่มีข้อมูล (ไม่ใช่แถวหัวคอลัมน์ Index -1)
                if (e.RowIndex >= 0)
                {
                    dataGridView_trans.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.DimGray;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dataGridView_trans_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    dataGridView_trans.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button_excel_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                button_excel.Image = Class_Image.resizeImage(Ppos.Properties.Resources.Excel, new Size(50, 50));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button_excel_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                button_excel.Image = Class_Image.resizeImage(Ppos.Properties.Resources.Excel, new Size(40, 40));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void label_date_Click(object sender, EventArgs e)
        {
            try
            {
                System.Windows.Forms.Label label_date = (System.Windows.Forms.Label)sender;

                if (label_date.Name == "label_date_from")
                {
                    Class_Parameter.calendar_title = "เริ่มวันที่";
                    Class_Parameter.calendar_day = label_date_from.Text.Split("/")[0];
                    Class_Parameter.calendar_month = label_date_from.Text.Split("/")[1];
                    Class_Parameter.calendar_year = label_date_from.Text.Split("/")[2];

                    Form_Calendar form_Calendar = new Form_Calendar();
                    form_Calendar.ShowDialog(this);

                    if (!form_Calendar.cancel)
                    {
                        DateTime date;
                        label_date_from.Text = form_Calendar.label_set_days.Text.Replace("-", "/");
                        bool isValid = DateTime.TryParseExact(label_date_from.Text,
                                              "dd/MM/yyyy",
                                              CultureInfo.InvariantCulture,
                                              DateTimeStyles.None,
                                              out date);
                        if (isValid)
                        {
                            currentDate_from = date;
                            Search();
                        }
                    }
                }
                else
                {
                    Class_Parameter.calendar_title = "ถึงวันที่";
                    Class_Parameter.calendar_day = label_date_to.Text.Split("/")[0];
                    Class_Parameter.calendar_month = label_date_to.Text.Split("/")[1];
                    Class_Parameter.calendar_year = label_date_to.Text.Split("/")[2];

                    Form_Calendar form_Calendar = new Form_Calendar();
                    form_Calendar.ShowDialog(this);

                    if (!form_Calendar.cancel)
                    {
                        DateTime date;
                        label_date_to.Text = form_Calendar.label_set_days.Text.Replace("-", "/");
                        bool isValid = DateTime.TryParseExact(label_date_to.Text,
                                              "dd/MM/yyyy",
                                              CultureInfo.InvariantCulture,
                                              DateTimeStyles.None,
                                              out date);
                        if (isValid)
                        {
                            currentDate_to = date;
                            Search();
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private string script_detail()
        {
            return @"WITH params AS (
    SELECT 
        '" + currentDate_from.ToString("yyyy-MM-dd") + @"' AS start_date,
        '" + currentDate_to.ToString("yyyy-MM-dd") + @"' AS end_date
)
SELECT  'สินค้าที่ขายจำนวนมากสุด' as title,i.name,max(i.qty) as qty , i.price
from(SELECT 
i.name ,
sum(ib.item_qty *ib.qty_small) as qty,
sum(ib.price_net) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false and ib.price_net > 0
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name) i
union all
SELECT 'สินค้าที่ขายจำนวนน้อยสุด',i.name,min(i.qty),i.price
from(SELECT 
i.name ,
sum(ib.item_qty *ib.qty_small) as qty,
sum(ib.price_net) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false and ib.price_net > 0
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name) i
union all
SELECT 'สินค้าที่ลดโปร ขายได้จำนวนมากสุด',i.name,max(i.qty),i.price
from(SELECT 
i.name ,
sum(case when ib.discount_promotion >0 then ib.item_qty *ib.qty_small else 0 end) as qty,
sum(case when ib.discount_promotion >0 then ib.price_net else 0 end) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false 
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name
having sum(case when ib.discount_promotion >0 then ib.item_qty *ib.qty_small else 0 end) > 0) i
union all
SELECT 'สินค้าที่ลดโปร ขายได้จำนวนน้อยสุด',i.name,min(i.qty),i.price
from(SELECT 
i.name ,
sum(case when ib.discount_promotion >0 then ib.item_qty *ib.qty_small else 0 end) as qty,
sum(case when ib.discount_promotion >0 then ib.price_net else 0 end) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false 
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name
having sum(case when ib.discount_promotion >0 then ib.item_qty *ib.qty_small else 0 end) > 0) i
union all
SELECT 'สินค้าที่ลดสมาชิก ขายได้จำนวนมากสุด',i.name,max(i.qty),i.price
from(SELECT 
i.name ,
sum(case when ib.discount_member >0 then ib.item_qty *ib.qty_small else 0 end) as qty,
sum(case when ib.discount_member >0 then ib.price_net else 0 end) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false and ib.price_net > 0
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name
having sum(case when ib.discount_member >0 then ib.item_qty *ib.qty_small else 0 end) > 0) i
union all
SELECT 'สินค้าที่ลดสมาชิก ขายได้จำนวนน้อยสุด',i.name,min(i.qty),i.price
from(SELECT 
i.name ,
sum(case when ib.discount_member >0 then ib.item_qty *ib.qty_small else 0 end) as qty,
sum(case when ib.discount_member >0 then ib.price_net else 0 end) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false and ib.price_net > 0
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name
having sum(case when ib.discount_member >0  then ib.item_qty *ib.qty_small else 0 end) > 0) i
union all
SELECT 'สินค้าที่ลดแต้มสมาชิก ขายได้จำนวนมากสุด',i.name,max(i.qty),i.price
from(SELECT 
i.name ,
sum(case when ib.discount_point >0 then ib.item_qty *ib.qty_small else 0 end) as qty,
sum(case when ib.discount_point >0 then ib.price_net else 0 end) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false and ib.price_net > 0
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name
having sum(case when ib.discount_point >0 then ib.item_qty *ib.qty_small else 0 end) > 0) i
union all
SELECT 'สินค้าที่ลดแต้มสมาชิก ขายได้จำนวนน้อยสุด',i.name,min(i.qty),i.price
from(SELECT 
i.name ,
sum(case when ib.discount_point >0 then ib.item_qty *ib.qty_small else 0 end) as qty,
sum(case when ib.discount_point >0 then ib.price_net else 0 end) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false and ib.price_net > 0
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name
having sum(case when ib.discount_point >0  then ib.item_qty *ib.qty_small else 0 end) > 0) i
union all
SELECT 'สินค้าที่ลดกำหนด ขายได้จำนวนมากสุด',i.name,max(i.qty),i.price
from(SELECT 
i.name ,
sum(case when ib.discount_custom >0 then ib.item_qty *ib.qty_small else 0 end) as qty,
sum(case when ib.discount_custom >0 then ib.price_net else 0 end) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false and ib.price_net > 0
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name
having sum(case when ib.discount_custom >0 then ib.item_qty *ib.qty_small else 0 end) > 0) i
union all
SELECT 'สินค้าที่ลดกำหนด ขายได้จำนวนน้อยสุด',i.name,min(i.qty),i.price
from(SELECT 
i.name ,
sum(case when ib.discount_custom >0 then ib.item_qty *ib.qty_small else 0 end) as qty,
sum(case when ib.discount_custom >0 then ib.price_net else 0 end) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false and ib.price_net > 0
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name
having sum(case when ib.discount_custom >0  then ib.item_qty *ib.qty_small else 0 end) > 0) i
union all
SELECT  'สินค้าที่ขายได้มูลค่ามากสุด' as หัวข้อ,i.name,i.qty , max(i.price) as price
from(SELECT 
i.name ,
sum(ib.item_qty *ib.qty_small) as qty,
sum(ib.price_net) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false and ib.price_net > 0
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name) i
union all
SELECT 'สินค้าที่ขายได้มูลค่าน้อยสุด',i.name,i.qty , min(i.price) as price
from(SELECT 
i.name ,
sum(ib.item_qty *ib.qty_small) as qty,
sum(ib.price_net) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false and ib.price_net > 0
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name) i
union all
SELECT 'สินค้าที่ลดโปร ขายได้มูลค่ามากสุด',i.name,i.qty , max(i.price) as price
from(SELECT 
i.name ,
sum(case when ib.discount_promotion >0 then ib.item_qty *ib.qty_small else 0 end) as qty,
sum(case when ib.discount_promotion >0 then ib.price_net else 0 end) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false 
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name
having sum(case when ib.discount_promotion >0 then ib.item_qty *ib.qty_small else 0 end) > 0) i
union all
SELECT 'สินค้าที่ลดโปร ขายได้มูลค่าน้อยสุด',i.name,i.qty , min(i.price) as price
from(SELECT 
i.name ,
sum(case when ib.discount_promotion >0 then ib.item_qty *ib.qty_small else 0 end) as qty,
sum(case when ib.discount_promotion >0 then ib.price_net else 0 end) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false 
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name
having sum(case when ib.discount_promotion >0 then ib.item_qty *ib.qty_small else 0 end) > 0) i
union all
SELECT 'สินค้าที่ลดสมาชิก ขายได้มูลค่ามากสุด',i.name,i.qty , max(i.price) as price
from(SELECT 
i.name ,
sum(case when ib.discount_member >0 then ib.item_qty *ib.qty_small else 0 end) as qty,
sum(case when ib.discount_member >0 then ib.price_net else 0 end) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false and ib.price_net > 0
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name
having sum(case when ib.discount_member >0 then ib.item_qty *ib.qty_small else 0 end) > 0) i
union all
SELECT 'สินค้าที่ลดสมาชิก ขายได้มูลค่าน้อยสุด',i.name,i.qty , min(i.price) as price
from(SELECT 
i.name ,
sum(case when ib.discount_member >0 then ib.item_qty *ib.qty_small else 0 end) as qty,
sum(case when ib.discount_member >0 then ib.price_net else 0 end) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false and ib.price_net > 0
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name
having sum(case when ib.discount_member >0  then ib.item_qty *ib.qty_small else 0 end) > 0) i
union all
SELECT 'สินค้าที่ลดแต้มสมาชิก ขายได้มูลค่ามากสุด',i.name,i.qty , max(i.price) as price
from(SELECT 
i.name ,
sum(case when ib.discount_point >0 then ib.item_qty *ib.qty_small else 0 end) as qty,
sum(case when ib.discount_point >0 then ib.price_net else 0 end) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false and ib.price_net > 0
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name
having sum(case when ib.discount_point >0 then ib.item_qty *ib.qty_small else 0 end) > 0) i
union all
SELECT 'สินค้าที่ลดแต้มสมาชิก ขายได้มูลค่าน้อยสุด',i.name,i.qty , min(i.price) as price
from(SELECT 
i.name ,
sum(case when ib.discount_point >0 then ib.item_qty *ib.qty_small else 0 end) as qty,
sum(case when ib.discount_point >0 then ib.price_net else 0 end) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false and ib.price_net > 0
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name
having sum(case when ib.discount_point >0  then ib.item_qty *ib.qty_small else 0 end) > 0) i
union all
SELECT 'สินค้าที่ลดกำหนด ขายได้มูลค่ามากสุด',i.name,i.qty , max(i.price) as price
from(SELECT 
i.name ,
sum(case when ib.discount_custom >0 then ib.item_qty *ib.qty_small else 0 end) as qty,
sum(case when ib.discount_custom >0 then ib.price_net else 0 end) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false and ib.price_net > 0
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name
having sum(case when ib.discount_custom >0 then ib.item_qty *ib.qty_small else 0 end) > 0) i
union all
SELECT 'สินค้าที่ลดกำหนด ขายได้มูลค่าน้อยสุด',i.name,i.qty , min(i.price) as price
from(SELECT 
i.name ,
sum(case when ib.discount_custom >0 then ib.item_qty *ib.qty_small else 0 end) as qty,
sum(case when ib.discount_custom >0 then ib.price_net else 0 end) as price
FROM Invoice_Head ih 
join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false and ib.price_net > 0
join Item i on i.code = ib.item_code 
CROSS JOIN params p
where ih.status = 'C'
and date(ih.created_date) BETWEEN p.start_date AND p.end_date
group by i.name
having sum(case when ib.discount_custom >0  then ib.item_qty *ib.qty_small else 0 end) > 0) i
";
        }

        private void button_excel_Click(object sender, EventArgs e)
        {
            try
            {
                if (backgroundWorker_excel.IsBusy)
                {
                    return;
                }
                if (dataGridView_trans.RowCount > 0)
                {
                    using (SaveFileDialog saveFileDialoge = new SaveFileDialog())
                    {
                        saveFileDialoge.FileName = "รายงานสรุป (" + currentDate_from.ToString("dd-MM-yyyy") + " ถึง " + currentDate_to.ToString("dd-MM-yyyy") + ")";
                        saveFileDialoge.DefaultExt = ".Xlsx";
                        saveFileDialoge.Filter = "Xlsx|*.Xlsx";
                        saveFileDialoge.Title = "บันทึกไฟล์";
                        saveFileDialoge.OverwritePrompt = false;

                        pictureBox_store.Focus();

                        if (saveFileDialoge.ShowDialog(this) == DialogResult.OK)
                        {
                            path_load = Class_FileHelper.GetUniqueFilePath(System.IO.Path.GetDirectoryName(saveFileDialoge.FileName)!, System.IO.Path.GetFileName(saveFileDialoge.FileName));

                            pictureBox_store.Focus();

                            tableLayoutPanel_top.Enabled = false;

                            Class_Parameter.runbackground = true;
                            button_excel.Text = "กำลังโหลด..";
                            backgroundWorker_excel.RunWorkerAsync();
                        }
                    }
                }
            }
            catch
            {
                Class_Parameter.runbackground = false;
            }
        }
        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
        private void backgroundWorker_excel_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                // เริ่มใส่ข้อมูล
                using (SQLiteConnection con_sqlite = new SQLiteConnection(Form_Login.sqlite_path))
                {
                    con_sqlite.Open();
                    using (SQLiteCommand cmd_sqlite = new SQLiteCommand(con_sqlite))
                    {
                        Excel.Application App  = new Excel.Application();
                        App.DisplayAlerts = false; // ปิดแจ้งเตือนกรณีบันทึกทับไฟล์เดิม
                        uint excelProcessId = 0;
                        GetWindowThreadProcessId((IntPtr)App.Hwnd, out excelProcessId);
                        Excel.Workbook Workbook = App.Workbooks.Add();
                        Excel.Sheets Sheets = Workbook.Worksheets;
                        Excel.Worksheet sheet1 = (Excel.Worksheet)Sheets[1];
                        Excel.Worksheet sheet2 = (Excel.Worksheet)Sheets.Add(After: sheet1);
                        Excel.Worksheet sheet3 = (Excel.Worksheet)Sheets.Add(After: sheet2);
                        Excel.Worksheet sheet4 = (Excel.Worksheet)Sheets.Add(After: sheet3);
                        Excel.Worksheet sheet5 = (Excel.Worksheet)Sheets.Add(After: sheet4);
                        Excel.Worksheet sheet6 = (Excel.Worksheet)Sheets.Add(After: sheet5);
                        Excel.Worksheet sheet7 = (Excel.Worksheet)Sheets.Add(After: sheet6);
                        Excel.Worksheet sheet8 = (Excel.Worksheet)Sheets.Add(After: sheet7);
                       
                        try
                        {
                           
                            sheet1.Name = "สรุป1";/////////////////////////////////////////////////////////////////////////////////////////////

                            Excel.Range colRange = sheet1.Columns[1]; // หรือใช้ xlWorksheet.Range["B:B"]

                            // 1. กำหนดแนวนอน: ชิดขวา (Right)
                            colRange.HorizontalAlignment = Excel.XlHAlign.xlHAlignRight;

                            // 2. กำหนดแนวตั้ง: กึ่งกลาง (Middle/Center)
                            colRange.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

                            sheet1.Cells[1, 1] = label1.Text;
                            sheet1.Cells[1, 2] = label_price_sum.Text;
                            sheet1.Cells[2, 1] = label2.Text;
                            sheet1.Cells[2, 2] = label_dis_pro.Text;
                            sheet1.Cells[3, 1] = label3.Text;
                            sheet1.Cells[3, 2] = label_dis_member.Text;
                            sheet1.Cells[4, 1] = label4.Text;
                            sheet1.Cells[4, 2] = label_dis_point.Text;
                            sheet1.Cells[5, 1] = label5.Text;
                            sheet1.Cells[5, 2] = label_dis_custom.Text;
                            sheet1.Cells[6, 1] = label6.Text;
                            sheet1.Cells[6, 2] = label_dis_round.Text;
                            sheet1.Cells[7, 1] = label7.Text;
                            sheet1.Cells[7, 2] = label_price_net.Text;
                            sheet1.Cells[8, 1] = label8.Text;
                            sheet1.Cells[8, 2] = label_transfer.Text;
                            sheet1.Cells[9, 1] = label9.Text;
                            sheet1.Cells[9, 2] = label_cash.Text;
                            sheet1.Cells[10, 1] = label10.Text;
                            sheet1.Cells[10, 2] = label_trx_no_sale.Text;
                            sheet1.Cells[11, 1] = label11.Text;
                            sheet1.Cells[11, 2] = label_count_dis_pro.Text;
                            sheet1.Cells[12, 1] = label12.Text;
                            sheet1.Cells[12, 2] = label_count_dis_member.Text;
                            sheet1.Cells[13, 1] = label13.Text;
                            sheet1.Cells[13, 2] = label_count_dis_point.Text;
                            sheet1.Cells[14, 1] = label14.Text;
                            sheet1.Cells[14, 2] = label_count_dis_custom.Text;
                            sheet1.Cells[15, 1] = label15.Text;
                            sheet1.Cells[15, 2] = label_count_dis_round.Text;
                            sheet1.Cells[16, 1] = label16.Text;
                            sheet1.Cells[16, 2] = label_trx_no_void.Text;
                            sheet1.Cells[17, 1] = label17.Text;
                            sheet1.Cells[17, 2] = label_price_net_void.Text;
                            sheet1.Cells[18, 1] = label18.Text;
                            sheet1.Cells[18, 2] = label_item_sale.Text;
                            sheet1.Cells[19, 1] = label19.Text;
                            sheet1.Cells[19, 2] = label_item_dis_pro.Text;
                            sheet1.Cells[20, 1] = label20.Text;
                            sheet1.Cells[20, 2] = label_item_dis_member.Text;
                            sheet1.Cells[21, 1] = label21.Text;
                            sheet1.Cells[21, 2] = label_item_dis_point.Text;
                            sheet1.Cells[22, 1] = label22.Text;
                            sheet1.Cells[22, 2] = label_item_dis_custom.Text;
                            sheet1.Cells[23, 1] = label23.Text;
                            sheet1.Cells[23, 2] = label_item_dis_round.Text;
                            sheet1.Cells[24, 1] = label24.Text;
                            sheet1.Cells[24, 2] = label_item_void.Text;
                            sheet1.Cells[25, 1] = label25.Text;
                            sheet1.Cells[25, 2] = label_qty_item_sale.Text;
                            sheet1.Cells[26, 1] = label26.Text;
                            sheet1.Cells[26, 2] = label_qty_dis_pro.Text;
                            sheet1.Cells[27, 1] = label27.Text;
                            sheet1.Cells[27, 2] = label_qty_dis_member.Text;
                            sheet1.Cells[28, 1] = label28.Text;
                            sheet1.Cells[28, 2] = label_qty_dis_point.Text;
                            sheet1.Cells[29, 1] = label29.Text;
                            sheet1.Cells[29, 2] = label_qty_dis_custom.Text;
                            sheet1.Cells[30, 1] = label30.Text;
                            sheet1.Cells[30, 2] = label_qty_dis_round.Text;
                            sheet1.Cells[31, 1] = label31.Text;
                            sheet1.Cells[31, 2] = label_qty_item_void.Text;

                            button_excel.Text = "100 % / 1";

                            sheet1.Columns.AutoFit();
                        
                            sheet2.Name = "สรุป2";/////////////////////////////////////////////////////////////////////////////////////////////

                            Excel.Range colRange2 = sheet2.Columns[1];
                            colRange2.HorizontalAlignment = Excel.XlHAlign.xlHAlignRight;
                            colRange2.VerticalAlignment = Excel.XlVAlign.xlVAlignCenter;

                            sheet2.Columns[1].NumberFormat = "@";
                            sheet2.Cells[1, 2] = "สินค้า";
                            sheet2.Columns[2].NumberFormat = "@";
                            sheet2.Cells[1, 3] = "จำนวน";
                            sheet2.Columns[3].NumberFormat = "General";
                            sheet2.Cells[1, 4] = "มูลค่า";
                            sheet2.Columns[4].NumberFormat = "General";
                            for (int i = 0; i < dataGridView_trans.Rows.Count; i++)
                            {

                                sheet2.Cells[i + 2, 1] = dataGridView_trans.Rows[i].Cells["title"].Value!.ToString();
                                sheet2.Cells[i + 2, 2] = dataGridView_trans.Rows[i].Cells["item_name"].Value!.ToString();
                                sheet2.Cells[i + 2, 3] = dataGridView_trans.Rows[i].Cells["item_qty"].Value!.ToString();
                                sheet2.Cells[i + 2, 4] = dataGridView_trans.Rows[i].Cells["item_price"].Value!.ToString();

                                button_excel.Text = "100 % / 2";
                            }

                            sheet2.Columns.AutoFit();

                            sheet3.Name = "ใบเสร็จ";//////////////////////////////////////////////////////////////////////////////////////////////

                            cmd_sqlite.CommandText = @"SELECT strftime('%d/%m/%Y',ih.created_date) as date_sale,time(ih.created_date) as time_sale, 
case when ih.status = 'C' then 'ขาย' else 'ยกเลิก' end as status, 
ih.trx_no, 
round(ih.item_qty,9) as item_qty, 
ih.price_sum, 
m.first_name||' '||m.last_name as member,
m.phone,
round(ih.point_increase ,9) as point_increase, 
round(ih.discount_member,9)as discount_member,  
round(ih.discount_point,9)as discount_point, 
round(ih.discount_promotion,9)as discount_promotion,  
round(ih.discount_custom,9)as discount_custom, 
round(ih.discount_round,9)as discount_round, 
round(ih.price_net,9)as price_net, 
round(ih.pay_cash,9)as pay_cash, 
round(ih.pay_transfer,9)as pay_transfer,   
round(ih.change,9)as change,   
round(ih.price_non_vat,9)as price_non_vat,   
round(ih.price_vat,9)as price_vat, 
round(ih.vat,9)as vat, 
strftime('%d/%m/%Y',ih.void_date) as date_void,time(ih.void_date) as time_void
FROM Invoice_Head ih
left join Member m on m.id = ih.id_member 
where date(ih.created_date) between '" + currentDate_from.ToString("yyyy-MM-dd") + @"' and '" + currentDate_to.ToString("yyyy-MM-dd") +@"'";

                            var er = cmd_sqlite.ExecuteReader();
                            dt_report = new System.Data.DataTable();
                            dt_report.Load(er);

                            if (dt_report.Rows.Count > 0)
                            {
                               // sheet3.Columns[1].NumberFormat = "";
                               // sheet3.Columns[2].NumberFormat = "";
                                sheet3.Columns[3].NumberFormat = "@";
                                sheet3.Columns[4].NumberFormat = "@";
                               // sheet3.Columns[5].NumberFormat = "";
                               // sheet3.Columns[6].NumberFormat = "";
                                sheet3.Columns[7].NumberFormat = "@";
                                sheet3.Columns[8].NumberFormat = "@";
                               /*sheet3.Columns[9].NumberFormat = "";
                                sheet3.Columns[10].NumberFormat = "";
                                sheet3.Columns[11].NumberFormat = "";
                                sheet3.Columns[12].NumberFormat = "";
                                sheet3.Columns[13].NumberFormat = "";
                                sheet3.Columns[14].NumberFormat = "";
                                sheet3.Columns[15].NumberFormat = "";
                                sheet3.Columns[16].NumberFormat = "";
                                sheet3.Columns[17].NumberFormat = "";
                                sheet3.Columns[18].NumberFormat = "";
                                sheet3.Columns[19].NumberFormat = "";
                                sheet3.Columns[20].NumberFormat = "";
                                sheet3.Columns[21].NumberFormat = "";*/
                                sheet3.Columns[22].NumberFormat = "@";
                                sheet3.Columns[23].NumberFormat = "@";
                                sheet3.Cells[1, 1] = "วันที่ขาย";                           
                                sheet3.Cells[1, 2] = "เวลาขาย";
                                sheet3.Cells[1, 3] = "สถานะ";
                                sheet3.Cells[1, 4] = "เลขใบเสร็จ";
                                sheet3.Cells[1, 5] = "จำนวนสินค้า";
                                sheet3.Cells[1, 6] = "มูลค่า";
                                sheet3.Cells[1, 7] = "สมาชิก";
                                sheet3.Cells[1, 8] = "เบอร์สมาชิก";
                                sheet3.Cells[1, 9] = "เพิ่มแต้มสมาชิก";
                                sheet3.Cells[1, 10] = "ส่วนลดสมาชิก";
                                sheet3.Cells[1, 11] = "ส่วนลดแต้มสมาชิก";
                                sheet3.Cells[1, 12] = "ส่วนลดโปรโมชั่น";
                                sheet3.Cells[1, 13] = "ส่วนลดกำหนด";
                                sheet3.Cells[1, 14] = "ส่วนลดปัดเศษ";
                                sheet3.Cells[1, 15] = "มูลค่าสุทธิ";
                                sheet3.Cells[1, 16] = "เงินสด";
                                sheet3.Cells[1, 17] = "เงินโอน";
                                sheet3.Cells[1, 18] = "เงินทอน";
                                sheet3.Cells[1, 19] = "สินค้าไม่มีภาษี";
                                sheet3.Cells[1, 20] = "สินค้าภาษี";
                                sheet3.Cells[1, 21] = "ภาษี";
                                sheet3.Cells[1, 22] = "วันที่ยกเลิกใบเสร็จ";
                                sheet3.Cells[1, 23] = "เวลายกเลิกใบเสร็จ";

                                sheet3.Activate();
                                sheet3.Application.ActiveWindow.SplitRow = 1;
                                sheet3.Application.ActiveWindow.FreezePanes = true;
                                // สร้างเส้น                
                                Excel.Range rangeAllBorders = sheet3.Range[sheet3.Cells[1, 1], sheet3.Cells[1, 23]];
                                rangeAllBorders.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                                rangeAllBorders.Borders.Weight = Excel.XlBorderWeight.xlThin;
                                rangeAllBorders.Borders.Color = ColorTranslator.ToOle(Color.Black);

                                for (int i = 0; i < dt_report.Rows.Count; i++)
                                {
                                    sheet3.Cells[i + 2, 1] = dt_report.Rows[i]["date_sale"].ToString();
                                    sheet3.Cells[i + 2, 2] = dt_report.Rows[i]["time_sale"].ToString();
                                    sheet3.Cells[i + 2, 3] = dt_report.Rows[i]["status"].ToString();
                                    sheet3.Cells[i + 2, 4] = dt_report.Rows[i]["trx_no"].ToString();
                                    sheet3.Cells[i + 2, 5] = dt_report.Rows[i]["item_qty"].ToString();
                                    sheet3.Cells[i + 2, 6] = dt_report.Rows[i]["price_sum"].ToString();
                                    sheet3.Cells[i + 2, 7] = dt_report.Rows[i]["member"].ToString();
                                    sheet3.Cells[i + 2, 8] = dt_report.Rows[i]["phone"].ToString();
                                    sheet3.Cells[i + 2, 9] = dt_report.Rows[i]["point_increase"].ToString();
                                    sheet3.Cells[i + 2, 10] = dt_report.Rows[i]["discount_member"].ToString();
                                    sheet3.Cells[i + 2, 11] = dt_report.Rows[i]["discount_point"].ToString();
                                    sheet3.Cells[i + 2, 12] = dt_report.Rows[i]["discount_promotion"].ToString();
                                    sheet3.Cells[i + 2, 13] = dt_report.Rows[i]["discount_custom"].ToString();
                                    sheet3.Cells[i + 2, 14] = dt_report.Rows[i]["discount_round"].ToString();
                                    sheet3.Cells[i + 2, 15] = dt_report.Rows[i]["price_net"].ToString();
                                    sheet3.Cells[i + 2, 16] = dt_report.Rows[i]["pay_cash"].ToString();
                                    sheet3.Cells[i + 2, 17] = dt_report.Rows[i]["pay_transfer"].ToString();
                                    sheet3.Cells[i + 2, 18] = dt_report.Rows[i]["change"].ToString();
                                    sheet3.Cells[i + 2, 19] = dt_report.Rows[i]["price_non_vat"].ToString();
                                    sheet3.Cells[i + 2, 20] = dt_report.Rows[i]["price_vat"].ToString();
                                    sheet3.Cells[i + 2, 21] = dt_report.Rows[i]["vat"].ToString();
                                    sheet3.Cells[i + 2, 22] = dt_report.Rows[i]["date_void"].ToString();
                                    sheet3.Cells[i + 2, 23] = dt_report.Rows[i]["time_void"].ToString();

                                    button_excel.Text = (((double)i + 1) * 100 / (double)dt_report.Rows.Count).ToString("0.00") + " % / 3";
                                }

                                sheet3.Columns.AutoFit();
                            }

                                

                            sheet4.Name = "สินค้า"; /////////////////////////////////////////////////////////////////////////////////////////////

                            cmd_sqlite.CommandText = @"SELECT strftime('%d/%m/%Y',ib.created_date) as date_sale,time(ib.created_date) as time_sale,  
strftime('%d/%m/%Y',ib.updated_date) as date_update,time(ib.updated_date) as time_update, 
ib.trx_no, 
case when ib.void = true then 'ลบ' else 'ขาย' end void, 
ib.item_barcode,  
ib.item_name, 
round(ib.item_qty,9) as item_qty,
ib.item_unit, 
round(ib.item_price, 9) as item_price,
round(ib.item_price_sum, 9) as item_price_sum,
round(ib.item_cost_avg, 9) as item_cost_avg,
ib.pro_type, 
ib.pro_desc, 
round(ib.discount_promotion,9) as discount_promotion, 
case when ib.premium = true then 'สินค้าแถม' else '' end as premium,
m.first_name||' '||m.last_name as member,
m.phone,
round(ib.percent_discount_member, 9) as percent_discount_member,
round(ib.discount_member,9) as discount_member,
round(ib.discount_point,9) as discount_point,
round(ib.discount_custom, 9) as discount_custom,
round(ib.discount_round, 9) as discount_round,
round(ib.price_net, 9) as price_net,
round(ib.price_non_vat, 9) as price_non_vat,
round(ib.price_vat, 9) as price_vat,
round(ib.vat,9) as vat
FROM Invoice_Body ib
left join Member m on m.id = ib.id_member 
where date(ib.created_date) between '" + currentDate_from.ToString("yyyy-MM-dd") + @"' and '" + currentDate_to.ToString("yyyy-MM-dd") + @"'";

                            er = cmd_sqlite.ExecuteReader();
                            dt_report = new System.Data.DataTable();
                            dt_report.Load(er);

                            if (dt_report.Rows.Count > 0)
                            {
                                sheet4.Columns[5].NumberFormat = "@";
                                sheet4.Columns[6].NumberFormat = "@";
                                sheet4.Columns[7].NumberFormat = "@";
                                sheet4.Columns[8].NumberFormat = "@";
                                sheet4.Columns[10].NumberFormat = "@";
                                sheet4.Columns[14].NumberFormat = "@";
                                sheet4.Columns[15].NumberFormat = "@";
                                sheet4.Columns[17].NumberFormat = "@";
                                sheet4.Columns[18].NumberFormat = "@";
                                sheet4.Columns[19].NumberFormat = "@";

                                sheet4.Cells[1, 1] = "วันที่ขาย";
                                sheet4.Cells[1, 2] = "เวลาขาย";
                                sheet4.Cells[1, 3] = "วันที่แก้ไข";
                                sheet4.Cells[1, 4] = "เวลาแก้ไข";
                                sheet4.Cells[1, 5] = "ใบเสร็จ";
                                sheet4.Cells[1, 6] = "สถานะ";
                                sheet4.Cells[1, 7] = "บาร์โค้ด";
                                sheet4.Cells[1, 8] = "สินค้า";
                                sheet4.Cells[1, 9] = "จำนวน";
                                sheet4.Cells[1, 10] = "หน่วย";
                                sheet4.Cells[1, 11] = "ราคาต่อหน่วย";
                                sheet4.Cells[1, 12] = "ราคารวม";
                                sheet4.Cells[1, 13] = "ต้นทุน";
                                sheet4.Cells[1, 14] = "ประเภทโปรโมชั่น";
                                sheet4.Cells[1, 15] = "รายละเอียดโปรโมชั่น";
                                sheet4.Cells[1, 16] = "ส่วนลดโปรโมชั่น";
                                sheet4.Cells[1, 17] = "สินค้าแถม";
                                sheet4.Cells[1, 18] = "สมาชิก";
                                sheet4.Cells[1, 19] = "เบอร์สมาชิก";
                                sheet4.Cells[1, 20] = "ส่วนลดต่อหน่วย(%)";
                                sheet4.Cells[1, 21] = "ส่วนลดสมาชิก";
                                sheet4.Cells[1, 22] = "ส่วนลดแต้มสมาชิก";
                                sheet4.Cells[1, 23] = "ส่วนลดกำหนด";
                                sheet4.Cells[1, 24] = "ส่วนลดปัดเศษ";
                                sheet4.Cells[1, 25] = "ราคาสุทธิ";
                                sheet4.Cells[1, 26] = "สินค้าไม่มีภาษี";
                                sheet4.Cells[1, 27] = "สินค้าภาษี";
                                sheet4.Cells[1, 28] = "ภาษี";

                                sheet4.Activate();
                                sheet4.Application.ActiveWindow.SplitRow = 1;
                                sheet4.Application.ActiveWindow.FreezePanes = true;
                                // สร้างเส้น                
                                Excel.Range rangeAllBorders = sheet4.Range[sheet4.Cells[1, 1], sheet4.Cells[1, 28]];
                                rangeAllBorders.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                                rangeAllBorders.Borders.Weight = Excel.XlBorderWeight.xlThin;
                                rangeAllBorders.Borders.Color = ColorTranslator.ToOle(Color.Black);

                                for (int i = 0; i < dt_report.Rows.Count; i++)
                                {
                                    sheet4.Cells[i + 2, 1] = dt_report.Rows[i]["date_sale"].ToString();
                                    sheet4.Cells[i + 2, 2] = dt_report.Rows[i]["time_sale"].ToString();
                                    sheet4.Cells[i + 2, 3] = dt_report.Rows[i]["date_update"].ToString();
                                    sheet4.Cells[i + 2, 4] = dt_report.Rows[i]["time_update"].ToString();
                                    sheet4.Cells[i + 2, 5] = dt_report.Rows[i]["trx_no"].ToString();
                                    sheet4.Cells[i + 2, 6] = dt_report.Rows[i]["void"].ToString();
                                    sheet4.Cells[i + 2, 7] = dt_report.Rows[i]["item_barcode"].ToString();
                                    sheet4.Cells[i + 2, 8] = dt_report.Rows[i]["item_name"].ToString();
                                    sheet4.Cells[i + 2, 9] = dt_report.Rows[i]["item_qty"].ToString();
                                    sheet4.Cells[i + 2, 10] = dt_report.Rows[i]["item_unit"].ToString();
                                    sheet4.Cells[i + 2, 11] = dt_report.Rows[i]["item_price"].ToString();
                                    sheet4.Cells[i + 2, 12] = dt_report.Rows[i]["item_price_sum"].ToString();
                                    sheet4.Cells[i + 2, 13] = dt_report.Rows[i]["item_cost_avg"].ToString();
                                    sheet4.Cells[i + 2, 14] = dt_report.Rows[i]["pro_type"].ToString();
                                    sheet4.Cells[i + 2, 15] = dt_report.Rows[i]["pro_desc"].ToString();
                                    sheet4.Cells[i + 2, 16] = dt_report.Rows[i]["discount_promotion"].ToString();
                                    sheet4.Cells[i + 2, 17] = dt_report.Rows[i]["premium"].ToString();
                                    sheet4.Cells[i + 2, 18] = dt_report.Rows[i]["member"].ToString();
                                    sheet4.Cells[i + 2, 19] = dt_report.Rows[i]["phone"].ToString();
                                    sheet4.Cells[i + 2, 20] = dt_report.Rows[i]["percent_discount_member"].ToString();
                                    sheet4.Cells[i + 2, 21] = dt_report.Rows[i]["discount_member"].ToString();
                                    sheet4.Cells[i + 2, 22] = dt_report.Rows[i]["discount_point"].ToString();
                                    sheet4.Cells[i + 2, 23] = dt_report.Rows[i]["discount_custom"].ToString();
                                    sheet4.Cells[i + 2, 24] = dt_report.Rows[i]["discount_round"].ToString();
                                    sheet4.Cells[i + 2, 25] = dt_report.Rows[i]["price_net"].ToString();
                                    sheet4.Cells[i + 2, 26] = dt_report.Rows[i]["price_non_vat"].ToString();
                                    sheet4.Cells[i + 2, 27] = dt_report.Rows[i]["price_vat"].ToString();
                                    sheet4.Cells[i + 2, 28] = dt_report.Rows[i]["vat"].ToString();

                                    button_excel.Text = (((double)i + 1) * 100 / (double)dt_report.Rows.Count).ToString("0.00") + " % / 4";
                                }
                                sheet4.Columns.AutoFit();
                            }
                            

                            sheet5.Name = "โปรโมชั่น";/////////////////////////////////////////////////////////////////////////////////////////////
                            cmd_sqlite.CommandText = @"SELECT strftime('%d/%m/%Y',p.created_date) as created_date,time(p.created_date) as created_time,  
strftime('%d/%m/%Y',p.updated_date) as updated_date,time(p.updated_date) as updated_time, 
p.pro_type, 
p.pro_desc, 
p.criterion_type, 
p.criterion_value, 
p.offer_type, 
p.offer_value, 
p.discount_type, 
p.repeat, 
date(p.start_datetime) as start_date, 
time(p.start_datetime) as start_time, 
date(p.end_datetime) as end_date, 
time(p.end_datetime) as end_time,  
case when p.mon = true then '1' else '' end as mon, 
case when p.tue = true then '1' else '' end as tue, 
case when p.wed = true then '1' else '' end as wed,
case when p.thu = true then '1' else '' end as thu, 
case when p.fri = true then '1' else '' end as fri, 
case when p.sat = true then '1' else '' end as sat, 
case when p.sun = true then '1' else '' end as sun, 
case when p.status = false then 'ลบโปรโมชั่น' else '' end as status
FROM Promotion p ";

                            er = cmd_sqlite.ExecuteReader();
                            dt_report = new System.Data.DataTable();
                            dt_report.Load(er);

                            if (dt_report.Rows.Count > 0)
                            {
                                sheet5.Columns[5].NumberFormat = "@";
                                sheet5.Columns[6].NumberFormat = "@";
                                sheet5.Columns[7].NumberFormat = "@";
                                sheet5.Columns[9].NumberFormat = "@";
                                sheet5.Columns[11].NumberFormat = "@";
                                sheet5.Columns[12].NumberFormat = "@";
                                sheet5.Columns[24].NumberFormat = "@";

                                sheet5.Cells[1, 1] = "วันที่สร้าง";
                                sheet5.Cells[1, 2] = "เวลาสร้าง";
                                sheet5.Cells[1, 3] = "วันที่แก้ไข";
                                sheet5.Cells[1, 4] = "เวลาแก้ไข";
                                sheet5.Cells[1, 5] = "ประเภท";
                                sheet5.Cells[1, 6] = "รายละเอียด";
                                sheet5.Cells[1, 7] = "เกณฑ์ส่วนลด";
                                sheet5.Cells[1, 8] = "ปริมาณ";
                                sheet5.Cells[1, 9] = "ประเภทส่วนลด";
                                sheet5.Cells[1, 10] = "ปริมาณ";
                                sheet5.Cells[1, 11] = "การคำนวน";
                                sheet5.Cells[1, 12] = "การใช้งานต่อใบเสร็จ";
                                sheet5.Cells[1, 13] = "วันที่เริ่มโปร";
                                sheet5.Cells[1, 14] = "เวลาเริ่มโปร";
                                sheet5.Cells[1, 15] = "วันที่หมดโปร";
                                sheet5.Cells[1, 16] = "เวลาหมดโปร";
                                sheet5.Cells[1, 17] = "วันจันทร์";
                                sheet5.Cells[1, 18] = "วันอังคาร";
                                sheet5.Cells[1, 19] = "วันพุธ";
                                sheet5.Cells[1, 20] = "วันพฤหัสบดี";
                                sheet5.Cells[1, 21] = "วันศุกร์";
                                sheet5.Cells[1, 22] = "วันเสาร์";
                                sheet5.Cells[1, 23] = "วันอาทิตย์";
                                sheet5.Cells[1, 24] = "สถานะ";

                                sheet5.Activate();
                                sheet5.Application.ActiveWindow.SplitRow = 1;
                                sheet5.Application.ActiveWindow.FreezePanes = true;
                                // สร้างเส้น                
                                Excel.Range rangeAllBorders = sheet5.Range[sheet5.Cells[1, 1], sheet5.Cells[1, 24]];
                                rangeAllBorders.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                                rangeAllBorders.Borders.Weight = Excel.XlBorderWeight.xlThin;
                                rangeAllBorders.Borders.Color = ColorTranslator.ToOle(Color.Black);

                                for (int i = 0; i < dt_report.Rows.Count; i++)
                                {
                                    sheet5.Cells[i + 2, 1] = dt_report.Rows[i]["created_date"].ToString();
                                    sheet5.Cells[i + 2, 2] = dt_report.Rows[i]["created_time"].ToString();
                                    sheet5.Cells[i + 2, 3] = dt_report.Rows[i]["updated_date"].ToString();
                                    sheet5.Cells[i + 2, 4] = dt_report.Rows[i]["updated_time"].ToString();
                                    sheet5.Cells[i + 2, 5] = dt_report.Rows[i]["pro_type"].ToString();
                                    sheet5.Cells[i + 2, 6] = dt_report.Rows[i]["pro_desc"].ToString();
                                    sheet5.Cells[i + 2, 7] = dt_report.Rows[i]["criterion_type"].ToString();
                                    sheet5.Cells[i + 2, 8] = dt_report.Rows[i]["criterion_value"].ToString();
                                    sheet5.Cells[i + 2, 9] = dt_report.Rows[i]["offer_type"].ToString();
                                    sheet5.Cells[i + 2, 10] = dt_report.Rows[i]["offer_value"].ToString();
                                    sheet5.Cells[i + 2, 11] = dt_report.Rows[i]["discount_type"].ToString();
                                    sheet5.Cells[i + 2, 12] = dt_report.Rows[i]["repeat"].ToString();
                                    sheet5.Cells[i + 2, 13] = dt_report.Rows[i]["start_date"].ToString();
                                    sheet5.Cells[i + 2, 14] = dt_report.Rows[i]["start_time"].ToString();
                                    sheet5.Cells[i + 2, 15] = dt_report.Rows[i]["end_date"].ToString();
                                    sheet5.Cells[i + 2, 16] = dt_report.Rows[i]["end_time"].ToString();
                                    sheet5.Cells[i + 2, 17] = dt_report.Rows[i]["mon"].ToString();
                                    sheet5.Cells[i + 2, 18] = dt_report.Rows[i]["tue"].ToString();
                                    sheet5.Cells[i + 2, 19] = dt_report.Rows[i]["wed"].ToString();
                                    sheet5.Cells[i + 2, 20] = dt_report.Rows[i]["thu"].ToString();
                                    sheet5.Cells[i + 2, 21] = dt_report.Rows[i]["fri"].ToString();
                                    sheet5.Cells[i + 2, 22] = dt_report.Rows[i]["sat"].ToString();
                                    sheet5.Cells[i + 2, 23] = dt_report.Rows[i]["sun"].ToString();
                                    sheet5.Cells[i + 2, 24] = dt_report.Rows[i]["status"].ToString();

                                    button_excel.Text = (((double)i + 1) * 100 / (double)dt_report.Rows.Count).ToString("0.00") + " % / 5";
                                }

                                sheet5.Columns.AutoFit();
                            }
                               

                            sheet6.Name = "เคลื่อนไหวสินค้า";/////////////////////////////////////////////////////////////////////////////////////////////

                            cmd_sqlite.CommandText = @"SELECT strftime('%d/%m/%Y',t.created_date) as created_date,time(t.created_date) as created_time,
t.trans_type || ' ' || t.trans_desc as trans_desc,
i.group_main ,
i.group_sub ,
t.item_barcode ,
i.name ,
round(t.small_qty_begin ,9) as small_qty_begin,
round(t.small_qty ,9) as small_qty,
round(t.small_qty_end ,9) as small_qty_end,
i.small_unit ,
round(t.small_cost_begin  ,9) as small_cost_begin,
round(t.small_cost ,9) as small_cost,
round(t.small_cost_end  ,9) as small_cost_end,
round(t.small_cost_end * t.small_qty_end ,9) as small_cost_end_total
from Transactions t 
join Item i on i.code = t.item_code
where date(t.created_date) between '" + currentDate_from.ToString("yyyy-MM-dd") + @"' and '" + currentDate_to.ToString("yyyy-MM-dd") + @"'";


                            er = cmd_sqlite.ExecuteReader();
                            dt_report = new System.Data.DataTable();
                            dt_report.Load(er);

                            if (dt_report.Rows.Count > 0)
                            {
                                sheet6.Columns[3].NumberFormat = "@";
                                sheet6.Columns[4].NumberFormat = "@";
                                sheet6.Columns[5].NumberFormat = "@";
                                sheet6.Columns[6].NumberFormat = "@";
                                sheet6.Columns[7].NumberFormat = "@";
                                sheet6.Columns[11].NumberFormat = "@";

                                sheet6.Cells[1, 1] = "วันที่";
                                sheet6.Cells[1, 2] = "เวลา";
                                sheet6.Cells[1, 3] = "ประเภท";
                                sheet6.Cells[1, 4] = "กลุ่มหลัก";
                                sheet6.Cells[1, 5] = "กลุ่มย่อย";
                                sheet6.Cells[1, 6] = "บาร์โค้ด";
                                sheet6.Cells[1, 7] = "สินค้า";
                                sheet6.Cells[1, 8] = "จำนวนเริ่มต้น";
                                sheet6.Cells[1, 9] = "จำนวน";
                                sheet6.Cells[1, 10] = "จำนวนสุทธิ";
                                sheet6.Cells[1, 11] = "หน่วย";
                                sheet6.Cells[1, 12] = "ต้นทุนต่อหน่วยเริ่มต้น";
                                sheet6.Cells[1, 13] = "ต้นทุนต่อหน่วย";
                                sheet6.Cells[1, 14] = "ต้นทุนต่อหน่วยสุทธิ";
                                sheet6.Cells[1, 15] = "ต้นทุนรวมสุทธิ";



                                sheet6.Activate();
                                sheet6.Application.ActiveWindow.SplitRow = 1;
                                sheet6.Application.ActiveWindow.FreezePanes = true;
                                // สร้างเส้น                
                                Excel.Range rangeAllBorders = sheet6.Range[sheet6.Cells[1, 1], sheet6.Cells[1, 15]];
                                rangeAllBorders.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                                rangeAllBorders.Borders.Weight = Excel.XlBorderWeight.xlThin;
                                rangeAllBorders.Borders.Color = ColorTranslator.ToOle(Color.Black);

                                for (int i = 0; i < dt_report.Rows.Count; i++)
                                {
                                    sheet6.Cells[i + 2, 1] = dt_report.Rows[i]["created_date"].ToString();
                                    sheet6.Cells[i + 2, 2] = dt_report.Rows[i]["created_time"].ToString();
                                    sheet6.Cells[i + 2, 3] = dt_report.Rows[i]["trans_desc"].ToString();
                                    sheet6.Cells[i + 2, 4] = dt_report.Rows[i]["group_main"].ToString();
                                    sheet6.Cells[i + 2, 5] = dt_report.Rows[i]["group_sub"].ToString();
                                    sheet6.Cells[i + 2, 6] = dt_report.Rows[i]["item_barcode"].ToString();
                                    sheet6.Cells[i + 2, 7] = dt_report.Rows[i]["name"].ToString();
                                    sheet6.Cells[i + 2, 8] = dt_report.Rows[i]["small_qty_begin"].ToString();
                                    sheet6.Cells[i + 2, 9] = dt_report.Rows[i]["small_qty"].ToString();
                                    sheet6.Cells[i + 2, 10] = dt_report.Rows[i]["small_qty_end"].ToString();
                                    sheet6.Cells[i + 2, 11] = dt_report.Rows[i]["small_unit"].ToString();
                                    sheet6.Cells[i + 2, 12] = dt_report.Rows[i]["small_cost_begin"].ToString();
                                    sheet6.Cells[i + 2, 13] = dt_report.Rows[i]["small_cost"].ToString();
                                    sheet6.Cells[i + 2, 14] = dt_report.Rows[i]["small_cost_end"].ToString();
                                    sheet6.Cells[i + 2, 15] = dt_report.Rows[i]["small_cost_end_total"].ToString();

                                    button_excel.Text = (((double)i + 1) * 100 / (double)dt_report.Rows.Count).ToString("0.00") + " % / 6";
                                }

                               sheet6.Columns.AutoFit();
                            }

                               

                            sheet7.Name = "สมาชิก";/////////////////////////////////////////////////////////////////////////////////////////////
                            cmd_sqlite.CommandText = @"SELECT strftime('%d/%m/%Y',created_date) as created_date,time(created_date) as created_time,  
strftime('%d/%m/%Y',updated_date) as updated_date,time(updated_date) as updated_time, 
phone, 
sex, 
nick_name, 
first_name, 
last_name, 
address, 
sub_district, 
district, 
province, 
postal_code, 
round(discount_percent,9) as discount_percent, 
round(sale_total, 9) as sale_total,
round(sale_ineffective_member, 9) as sale_ineffective_member,
round(sale_effective_member, 9) as sale_effective_member,
round(sale_per_point, 9) as sale_per_point,
round(point_increase, 9) as point_increase,
round(point_decrease, 9) as point_decrease,
round(point_balance, 9) as point_balance,
case when status = true then '' else 'ลบสมาชิก' end as status
FROM Member";


                            er = cmd_sqlite.ExecuteReader();
                            dt_report = new System.Data.DataTable();
                            dt_report.Load(er);

                            if (dt_report.Rows.Count > 0)
                            {
                                sheet7.Columns[5].NumberFormat = "@";
                                sheet7.Columns[6].NumberFormat = "@";
                                sheet7.Columns[7].NumberFormat = "@";
                                sheet7.Columns[8].NumberFormat = "@";
                                sheet7.Columns[9].NumberFormat = "@";
                                sheet7.Columns[10].NumberFormat = "@";
                                sheet7.Columns[11].NumberFormat = "@";
                                sheet7.Columns[12].NumberFormat = "@";
                                sheet7.Columns[13].NumberFormat = "@";
                                sheet7.Columns[14].NumberFormat = "@";
                                sheet7.Columns[23].NumberFormat = "@";

                                sheet7.Cells[1, 1] = "วันที่สร้าง";
                                sheet7.Cells[1, 2] = "เวลาสร้าง";
                                sheet7.Cells[1, 3] = "วันที่แก้ไข";
                                sheet7.Cells[1, 4] = "เวลาแก้ไข";
                                sheet7.Cells[1, 5] = "เบอร์โทร";
                                sheet7.Cells[1, 6] = "เพศ";
                                sheet7.Cells[1, 7] = "ชื่อเล่น";
                                sheet7.Cells[1, 8] = "ชื่อจริง";
                                sheet7.Cells[1, 9] = "นามสกุล";
                                sheet7.Cells[1, 10] = "ที่อยู่";
                                sheet7.Cells[1, 11] = "ตำบล";
                                sheet7.Cells[1, 12] = "อำเภอ";
                                sheet7.Cells[1, 13] = "จังหวัด";
                                sheet7.Cells[1, 14] = "ไปรษณีย์";
                                sheet7.Cells[1, 15] = "ส่วนลดต่อหน่วย(%)";
                                sheet7.Cells[1, 16] = "รวมมูลค่าขาย";
                                sheet7.Cells[1, 17] = "ขายสินค้าไม่ได้แต้ม";
                                sheet7.Cells[1, 18] = "ขายสินค้าได้แต้ม";
                                sheet7.Cells[1, 19] = "ราคาขายต่อ 1 แต้ม";
                                sheet7.Cells[1, 20] = "เพิ่มแต้มรวม";
                                sheet7.Cells[1, 21] = "ลดแต้มรวม";
                                sheet7.Cells[1, 22] = "แต้มคงเหลือ";
                                sheet7.Cells[1, 23] = "สถานะ";

                                sheet7.Activate();
                                sheet7.Application.ActiveWindow.SplitRow = 1;
                                sheet7.Application.ActiveWindow.FreezePanes = true;
                                // สร้างเส้น                
                                Excel.Range rangeAllBorders = sheet7.Range[sheet7.Cells[1, 1], sheet7.Cells[1, 23]];
                                rangeAllBorders.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                                rangeAllBorders.Borders.Weight = Excel.XlBorderWeight.xlThin;
                                rangeAllBorders.Borders.Color = ColorTranslator.ToOle(Color.Black);
                                for (int i = 0; i < dt_report.Rows.Count; i++)
                                {
                                    sheet7.Cells[i + 2, 1] = dt_report.Rows[i]["created_date"].ToString();
                                    sheet7.Cells[i + 2, 2] = dt_report.Rows[i]["created_time"].ToString();
                                    sheet7.Cells[i + 2, 3] = dt_report.Rows[i]["updated_date"].ToString();
                                    sheet7.Cells[i + 2, 4] = dt_report.Rows[i]["updated_time"].ToString();
                                    sheet7.Cells[i + 2, 5] = dt_report.Rows[i]["phone"].ToString();
                                    sheet7.Cells[i + 2, 6] = dt_report.Rows[i]["sex"].ToString();
                                    sheet7.Cells[i + 2, 7] = dt_report.Rows[i]["nick_name"].ToString();
                                    sheet7.Cells[i + 2, 8] = dt_report.Rows[i]["first_name"].ToString();
                                    sheet7.Cells[i + 2, 9] = dt_report.Rows[i]["last_name"].ToString();
                                    sheet7.Cells[i + 2, 10] = dt_report.Rows[i]["address"].ToString();
                                    sheet7.Cells[i + 2, 11] = dt_report.Rows[i]["sub_district"].ToString();
                                    sheet7.Cells[i + 2, 12] = dt_report.Rows[i]["district"].ToString();
                                    sheet7.Cells[i + 2, 13] = dt_report.Rows[i]["province"].ToString();
                                    sheet7.Cells[i + 2, 14] = dt_report.Rows[i]["postal_code"].ToString();
                                    sheet7.Cells[i + 2, 15] = dt_report.Rows[i]["discount_percent"].ToString();
                                    sheet7.Cells[i + 2, 16] = dt_report.Rows[i]["sale_total"].ToString();
                                    sheet7.Cells[i + 2, 17] = dt_report.Rows[i]["sale_ineffective_member"].ToString();
                                    sheet7.Cells[i + 2, 18] = dt_report.Rows[i]["sale_effective_member"].ToString();
                                    sheet7.Cells[i + 2, 19] = dt_report.Rows[i]["sale_per_point"].ToString();
                                    sheet7.Cells[i + 2, 20] = dt_report.Rows[i]["point_increase"].ToString();
                                    sheet7.Cells[i + 2, 21] = dt_report.Rows[i]["point_decrease"].ToString();
                                    sheet7.Cells[i + 2, 22] = dt_report.Rows[i]["point_balance"].ToString();
                                    sheet7.Cells[i + 2, 23] = dt_report.Rows[i]["status"].ToString();

                                    button_excel.Text = (((double)i + 1) * 100 / (double)dt_report.Rows.Count).ToString("0.00") + " % / 7";
                                }

                                sheet7.Columns.AutoFit();

                            }
                               

                            sheet8.Name = "เคลื่อนไหวแต้มสมาชิก";/////////////////////////////////////////////////////////////////////////////////////////////
                            cmd_sqlite.CommandText = @"SELECT strftime('%d/%m/%Y',mpb.created_date) as created_date,time(mpb.created_date) as created_time,  
m.phone ,
mpb.trans_type, 
mpb.trans_desc,  
round(mpb.point_begin, 9) as point_begin,
round(mpb.point_increase, 9) as point_increase,
round(mpb.point_decrease, 9) as point_decrease,
round(mpb.point_end, 9) as point_end
FROM Member_Point_Balance mpb
join Member m on m.id = mpb.id_member 
where date(mpb.created_date) between '" + currentDate_from.ToString("yyyy-MM-dd") + @"' and '" + currentDate_to.ToString("yyyy-MM-dd") + @"'";


                            er = cmd_sqlite.ExecuteReader();
                            dt_report = new System.Data.DataTable();
                            dt_report.Load(er);

                            if (dt_report.Rows.Count > 0)
                            {
                                sheet8.Columns[3].NumberFormat = "@";
                                sheet8.Columns[4].NumberFormat = "@";
                                sheet8.Columns[5].NumberFormat = "@";

                                sheet8.Cells[1, 1] = "วันที่";
                                sheet8.Cells[1, 2] = "เวลา";
                                sheet8.Cells[1, 3] = "เบอร์โทร";
                                sheet8.Cells[1, 4] = "ประเภท";
                                sheet8.Cells[1, 5] = "รายละเอียด";
                                sheet8.Cells[1, 6] = "แต้มเริ่มต้น";
                                sheet8.Cells[1, 7] = "เพิ่มแต้ม";
                                sheet8.Cells[1, 8] = "ลดแต้ม";
                                sheet8.Cells[1, 9] = "แต้มคงเหลือสุทธิ";

                                sheet8.Activate();
                                sheet8.Application.ActiveWindow.SplitRow = 1;
                                sheet8.Application.ActiveWindow.FreezePanes = true;
                                // สร้างเส้น                
                                Excel.Range rangeAllBorders = sheet8.Range[sheet8.Cells[1, 1], sheet8.Cells[1, 9]];
                                rangeAllBorders.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                                rangeAllBorders.Borders.Weight = Excel.XlBorderWeight.xlThin;
                                rangeAllBorders.Borders.Color = ColorTranslator.ToOle(Color.Black);

                                for (int i = 0; i < dt_report.Rows.Count; i++)
                                {
                                    sheet8.Cells[i + 2, 1] = dt_report.Rows[i]["created_date"].ToString();
                                    sheet8.Cells[i + 2, 2] = dt_report.Rows[i]["created_time"].ToString();
                                    sheet8.Cells[i + 2, 3] = dt_report.Rows[i]["phone"].ToString();
                                    sheet8.Cells[i + 2, 4] = dt_report.Rows[i]["trans_type"].ToString();
                                    sheet8.Cells[i + 2, 5] = dt_report.Rows[i]["trans_desc"].ToString();
                                    sheet8.Cells[i + 2, 6] = dt_report.Rows[i]["point_begin"].ToString();
                                    sheet8.Cells[i + 2, 7] = dt_report.Rows[i]["point_increase"].ToString();
                                    sheet8.Cells[i + 2, 8] = dt_report.Rows[i]["point_decrease"].ToString();
                                    sheet8.Cells[i + 2, 9] = dt_report.Rows[i]["point_end"].ToString();

                                    button_excel.Text = (((double)i + 1) * 100 / (double)dt_report.Rows.Count).ToString("0.00") + " % / 8";
                                }
                                sheet8.Columns.AutoFit();
                            }
                               

                           

                            // กำหนดให้ Sheet แรกเป็น Active Sheet ก่อนบันทึก
                            Excel.Worksheet firstSheet = (Excel.Worksheet)Workbook.Sheets[1];
                            firstSheet.Activate();

                            // (ทางเลือก) เลือกให้ Cursor ไปอยู่ที่ Cell A1 ของ Sheet แรกด้วย
                            firstSheet.Range["A1"].Select();


                            App.DisplayAlerts = false;
                            App.Visible = false; // ซ่อนหน้าต่าง Excel ไว้เบื้องหลังขณะทำงาน
                            Workbook.SaveAs(path_load);
                           
                        }
                        finally
                        {

                            // ปิดแบบนุ่มนวลก่อน
                            try { App.Quit(); } catch { }

                            // สั่งจัดการขั้นเด็ดขาดดึง Process เจาะจงตัวนี้มาสั่งปิดทันที [2]
                            if (excelProcessId != 0)
                            {
                                try
                                {
                                    Process excelProcess = Process.GetProcessById((int)excelProcessId);
                                    if (excelProcess != null && !excelProcess.HasExited)
                                    {
                                        excelProcess.Kill(); // ตัดจบกระบวนการทันที ไม่เหลือค้างแน่นอน [2]
                                    }
                                }
                                catch { /* หากกระบวนการปิดไปแล้ว จะข้ามส่วนนี้อัตโนมัติ */}
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Class_Parameter.runbackground = false;
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
      
        private void backgroundWorker_excel_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {

                Class_ExcelHelper.AskAndOpenExcel(path_load);
             //   MessageBox.Show(path_load, "ดาวน์โหลดไฟล์ เรียบร้อย", MessageBoxButtons.OK, MessageBoxIcon.Information);

                button_excel.Text = "โหลด";

                tableLayoutPanel_top.Enabled = true;;

                Class_Parameter.runbackground = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
