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
using System.Text;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace Ppos
{
    public partial class Form_Report_Sale : Form
    {
        string set_item_total, set_small_barcode = "";
        string path_load;
        int set_search = 5, count_set_search = 0;
        int set_trans = 5, count_set_trans = 0;
        DataTable dt_trans, dt;
        string sort = "desc";
        int Limit = 20, Limit_trans = 0; // จำนวนแสดงผล
        DateTime currentDate_from = DateTime.Now, currentDate_to = DateTime.Now;
        BackgroundWorker worker_trans,worker_excel;
        public Form_Report_Sale()
        {
            InitializeComponent();
            try
            {
                this.DoubleBuffered = true;
                // ปรับขนาด tablelayoutpanel_back
                new TableLayoutResizer(tableLayoutPanel_back, this);

                dataGridView_trans.Columns["NO"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                dataGridView_trans.Columns["trx_no"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                dataGridView_trans.Columns["item_time"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                dataGridView_trans.Columns["item_barcode"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                dataGridView_trans.Columns["item_name"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                dataGridView_trans.Columns["item_qty"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                dataGridView_trans.Columns["item_unit"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);             
                dataGridView_trans.Columns["item_price_sum"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                dataGridView_trans.Columns["dis_pro"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                dataGridView_trans.Columns["dis_member"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                dataGridView_trans.Columns["dis_custom"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                dataGridView_trans.Columns["dis_point"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                dataGridView_trans.Columns["dis_round"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                dataGridView_trans.Columns["price_net"]!.DefaultCellStyle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
                dataGridView_trans.Columns["price_non_vat"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                dataGridView_trans.Columns["price_vat"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                dataGridView_trans.Columns["vat"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);

                dataGridView_trans.Columns["item_price_sum"]!.DefaultCellStyle.BackColor = Color.FromArgb(200, 255, 200);
                dataGridView_trans.Columns["dis_pro"]!.DefaultCellStyle.BackColor = Color.FromArgb(160, 255, 160);
                dataGridView_trans.Columns["dis_member"]!.DefaultCellStyle.BackColor = Color.FromArgb(160, 255, 160);
                dataGridView_trans.Columns["dis_custom"]!.DefaultCellStyle.BackColor = Color.FromArgb(160, 255, 160);
                dataGridView_trans.Columns["dis_point"]!.DefaultCellStyle.BackColor = Color.FromArgb(160, 255, 160);
                dataGridView_trans.Columns["dis_round"]!.DefaultCellStyle.BackColor = Color.FromArgb(160, 255, 160);
                dataGridView_trans.Columns["price_net"]!.DefaultCellStyle.BackColor = Color.FromArgb(128, 255, 128);

                dataGridView_trans.Columns["NO"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                dataGridView_trans.Columns["trx_no"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                dataGridView_trans.Columns["item_time"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                dataGridView_trans.Columns["item_barcode"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                dataGridView_trans.Columns["item_name"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                dataGridView_trans.Columns["item_qty"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                dataGridView_trans.Columns["item_price_sum"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                dataGridView_trans.Columns["dis_pro"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                dataGridView_trans.Columns["dis_member"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                dataGridView_trans.Columns["dis_custom"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                dataGridView_trans.Columns["dis_point"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                dataGridView_trans.Columns["dis_round"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                dataGridView_trans.Columns["price_net"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                dataGridView_trans.Columns["price_non_vat"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                dataGridView_trans.Columns["price_vat"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                dataGridView_trans.Columns["vat"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;

                dataGridView_trans.Columns["NO"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomCenter;
                dataGridView_trans.Columns["trx_no"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomCenter;
                dataGridView_trans.Columns["item_time"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomCenter;
                dataGridView_trans.Columns["item_barcode"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomCenter;
                dataGridView_trans.Columns["item_name"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomCenter;
                dataGridView_trans.Columns["item_qty"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomRight;
                dataGridView_trans.Columns["item_price_sum"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomRight;
                dataGridView_trans.Columns["dis_pro"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomRight;
                dataGridView_trans.Columns["dis_member"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomRight;
                dataGridView_trans.Columns["dis_custom"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomRight;
                dataGridView_trans.Columns["dis_point"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomRight;
                dataGridView_trans.Columns["dis_round"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomRight;
                dataGridView_trans.Columns["price_net"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomRight;
                dataGridView_trans.Columns["price_non_vat"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomRight;
                dataGridView_trans.Columns["price_vat"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomRight;
                dataGridView_trans.Columns["vat"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomRight;

                dataGridView_item.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(dataGridView_item, true, null);
                dataGridView_trans.GetType().GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(dataGridView_trans, true, null);

                foreach (DataGridViewColumn column in dataGridView_item.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
                foreach (DataGridViewColumn column in dataGridView_trans.Columns)
                {
                    column.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
                new Class_TouchGrid(dataGridView_item);
                new Class_TouchGrid(dataGridView_trans);

                dataGridView_item.ColumnHeadersDefaultCellStyle.BackColor = Color.Lime;
                dataGridView_trans.ColumnHeadersDefaultCellStyle.BackColor = Color.White;
                dataGridView_item.EnableHeadersVisualStyles = false;
                dataGridView_trans.EnableHeadersVisualStyles = false;

                // เพิ่ม Code นี้ใน Constructor หรือ Form_Load เพื่อผูก Event
                dataGridView_item.MouseWheel += new MouseEventHandler(dataGridView_item_MouseWheel!);
                dataGridView_trans.MouseWheel += new MouseEventHandler(dataGridView_trans_MouseWheel!);

                pictureBox_item.Image = Ppos.Properties.Resources.picture_dark;
                button_excel.Image = Class_Image.resizeImage(Ppos.Properties.Resources.Excel, new Size(40, 40));

                button_sort.Image = Class_Image.resizeImage(Ppos.Properties.Resources.adjustUp, new Size(30, 40));

                label_date_from.Text = DateTime.Now.ToString("dd/MM/yyyy");
                label_date_to.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }
            catch
            {
                this.Close();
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
        // ฟังก์ชันควบคุมการเลื่อนเมื่อหมุน Mouse Wheel
        private void dataGridView_item_MouseWheel(object sender, MouseEventArgs e)
        {
            // ตรวจสอบว่ามีข้อมูลใน DataGridView หรือไม่
            if (dataGridView_item.RowCount == 0) return;

            // ดึงค่าดัชนีแถวปัจจุบันที่แสดงอยู่บนสุด
            int currentIndex = dataGridView_item.FirstDisplayedScrollingRowIndex;
            if (currentIndex < 0) currentIndex = 0;

            // e.Delta > 0 คือหมุนขึ้น (เลื่อนบรรทัดขึ้น), e.Delta < 0 คือหมุนลง (เลื่อนบรรทัดลง)
            int scrollLines = 1; // จำนวนแถวที่ต้องการให้เลื่อนต่อการหมุน 1 กริ๊ก
            int newIndex = currentIndex + (e.Delta > 0 ? -scrollLines : scrollLines);

            // ตรวจสอบไม่ให้ดัชนีหลุดขอบบนและขอบล่างของตาราง
            if (newIndex < 0)
            {
                newIndex = 0;
            }
            else if (newIndex >= dataGridView_item.RowCount)
            {
                newIndex = dataGridView_item.RowCount - 1;
            }

            // สั่งให้ตารางเลื่อนไปยังแถวที่คำนวณได้
            dataGridView_item.FirstDisplayedScrollingRowIndex = newIndex;
        }
        private void Form_Report_Sale_Load(object sender, EventArgs e)
        {
            try
            {
                using (SQLiteConnection con_sqlite = new SQLiteConnection(Form_Login.sqlite_path))
                {
                    con_sqlite.Open();
                    using (SQLiteCommand cmd_sqlite = new SQLiteCommand(con_sqlite))
                    {
                        // count item
                        cmd_sqlite.CommandText = "select count(code) from Item where status = 1";
                        using (var reader = cmd_sqlite.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // อ่านค่าจากคอลัมน์แรก (ดัชนี 0) มาใส่ใน Source
                                label_search.Text = Convert.ToInt32(reader[0].ToString()).ToString("#,##0");
                            }
                            set_item_total = label_search.Text;
                        }
                    }
                }
                search();
                search_trans();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void textBox_search_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!timer_search.Enabled)
                {
                    timer_search.Start();
                }
                count_set_search = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void timer_search_Tick(object sender, EventArgs e)
        {
            try
            {
                count_set_search++;
                if (count_set_search >= set_search)
                {
                    timer_search.Stop();
                    count_set_search = 0;
                    search();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void search()
        {
            try
            {
                dataGridView_item.Rows.Clear();

                using (SQLiteConnection con_sqlite = new SQLiteConnection(Form_Login.sqlite_path))
                {
                    con_sqlite.Open();
                    using (SQLiteCommand cmd_sqlite = new SQLiteCommand(con_sqlite))
                    {
                        cmd_sqlite.CommandText = "SELECT small_barcode,code,group_main,group_sub,name " +
                                                 "from Item " +
                                                 "WHERE status = 1 ";
                        if (textBox_search.Text != "")
                        {
                            cmd_sqlite.CommandText += "and " +
                                                    "(name like '%" + textBox_search.Text + "%' or " +
                                                    "small_barcode like '%" + textBox_search.Text + "%' or " +
                                                    "medium_barcode like '%" + textBox_search.Text + "%' or " +
                                                    "large_barcode like '%" + textBox_search.Text + "%') "
                                                    ;
                        }
                        cmd_sqlite.CommandText += "order by code desc ";
                        if (Limit > 0)
                        {
                            cmd_sqlite.CommandText += "limit " + Limit;
                        }
                        var er = cmd_sqlite.ExecuteReader();
                        dt = new DataTable();
                        dt.Load(er);

                        if (dt.Rows.Count > 0)
                        {
                            bool selected = false;
                            for (int i = 0; i < dt.Rows.Count; i++)
                            {
                                dataGridView_item.Rows.Add(
                                   dt.Rows[i]["small_barcode"].ToString()!,
                                   dt.Rows[i]["code"].ToString()!,
                                   dt.Rows[i]["group_main"].ToString()!,
                                   dt.Rows[i]["group_sub"].ToString()!,
                                   dt.Rows[i]["name"].ToString()!
                                    );
                                if (dt.Rows[i]["small_barcode"].ToString() == set_small_barcode)
                                {
                                    selected = true;
                                    dataGridView_item.Rows[i].Selected = true;
                                }

                            }
                            if (!selected)
                            {
                                dataGridView_item.ClearSelection();
                                if (dt.Rows.Count == 1) // มีรายการเดียว ทำการ กด
                                {
                                    dataGridView_item_CellClick(dataGridView_item, new DataGridViewCellEventArgs(4, 0));

                                }

                            }

                        }
                    }
                    con_sqlite.Close();
                }
                // นับจำนวนค้นหา
                label_search.Text = set_item_total;
                if (dt.Rows.Count > 0)
                {
                    label_search.Text = dt.Rows.Count.ToString("#,##0") + " / " + set_item_total;
                }

                textBox_search.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dataGridView_item_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    // ป้องการกดซ้ำ
                    if (dataGridView_item.Rows[e.RowIndex].Cells["small_barcode"].Value!.ToString() != set_small_barcode)
                    {
                        set_small_barcode = dataGridView_item.Rows[e.RowIndex].Cells["small_barcode"].Value!.ToString()!;
                        //////////// ค้นหาภาพ
                        if (System.IO.File.Exists(Form_Login.item_path + @"\" + dataGridView_item.Rows[e.RowIndex].Cells["small_barcode"].Value!.ToString() + ".Png"))
                        {
                            using (FileStream bitmapFile = new FileStream(Form_Login.item_path + @"\" + dataGridView_item.Rows[e.RowIndex].Cells["small_barcode"].Value!.ToString() + ".Png", FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                            {
                                pictureBox_item.Image = new Bitmap(bitmapFile);

                            }
                        }
                        else
                        {
                            pictureBox_item.Image = Ppos.Properties.Resources.picture_dark;
                        }

                        label_item_name.Text = dataGridView_item.Rows[e.RowIndex].Cells["name"].Value!.ToString();
                    }
                    else
                    {
                        dataGridView_item.ClearSelection();
                        label_item_name.Text = "";
                        set_small_barcode = "";
                        pictureBox_item.Image = Ppos.Properties.Resources.picture_dark;
                    }
                    if (backgroundWorker_report.IsBusy)
                    {
                        backgroundWorker_report.CancelAsync();
                        while (backgroundWorker_report.IsBusy)
                        {
                            // ป้องกัน UI ค้างระหว่างรอ Thread ปิดตัว
                            System.Windows.Forms.Application.DoEvents();
                        }
                    }

                    count_set_trans = 0;
                    dataGridView_trans.Rows.Clear();
                    if (!timer_date.Enabled)
                    {
                        timer_date.Start();
                    }
                }

            }
            catch
            {
               // dataGridView_item.Enabled = true;
            }
        }
        public void search_trans()
        {
            try
            {
                if (backgroundWorker_report.IsBusy)
                {
                    return;
                }
                tableLayoutPanel_top.Enabled = false;
               // dataGridView_item.Enabled = false;
                dataGridView_trans.Rows.Clear();

                using (SQLiteConnection con_sqlite = new SQLiteConnection(Form_Login.sqlite_path))
                {
                    con_sqlite.Open();
                    using (SQLiteCommand cmd_sqlite = new SQLiteCommand(con_sqlite))
                    {
                        cmd_sqlite.CommandText = @"SELECT ih.trx_no,
                                                   max(time(ib.created_date)) as time,
                                                   ib.created_date,
                                                   ib.item_barcode,
                                                   i.name as item_name,
                                                   sum(ib.item_qty) as item_qty,
                                                   ib.item_unit,
                                                   sum(ib.item_price_sum) as item_price_sum,
                                                   sum(ib.discount_promotion) as dis_pro,
                                                   sum(ib.discount_member) as dis_member,
                                                   sum(ib.discount_custom) as dis_custom,
                                                   sum(ib.discount_point) as dis_point,
                                                   sum(ib.discount_round) as dis_round,
                                                   sum(ib.price_net) as price_net,
                                                   sum(ib.price_non_vat) as price_non_vat,
                                                   sum(ib.price_vat) as price_vat,
                                                   sum(ib.vat) as vat
                                                   from Invoice_Head ih 
                                                   join Invoice_Body ib on ih.trx_no = ib.trx_no and ib.void = false
                                                   join item i on i.code = ib.item_code 
                                                   where ih.status = 'C' ";
                        if (set_small_barcode != "")
                        {
                            cmd_sqlite.CommandText += "and i.small_barcode = '" + set_small_barcode + "' ";
                        }


                        cmd_sqlite.CommandText += @"and date(ih.created_date) between '" + currentDate_from.ToString("yyyy-MM-dd") + @"' and '" + currentDate_to.ToString("yyyy-MM-dd") + @"' 
                                                   group by ih.trx_no,ib.item_barcode,i.name,ib.item_unit
                                                   order by ih.trx_no " + sort + " ";

                        if (Limit_trans > 0)
                        {
                            cmd_sqlite.CommandText += "limit " + Limit_trans;
                        }
                        using (var er = cmd_sqlite.ExecuteReader())
                        {
                            dt_trans = new DataTable();
                            dt_trans.Load(er);
                        }
                           

                         tableLayoutPanel_top.Enabled = true;

                        if (dt_trans.Rows.Count > 0)
                        {
                            dataGridView_trans.Columns["NO"]!.HeaderText = "";
                            dataGridView_trans.Columns["trx_no"]!.HeaderText = "ใบเสร็จ" + Environment.NewLine + "0";
                            dataGridView_trans.Columns["item_time"]!.HeaderText = " " + Environment.NewLine + " ";
                            dataGridView_trans.Columns["item_barcode"]!.HeaderText = "บาร์โค้ด" + Environment.NewLine + "0";
                            dataGridView_trans.Columns["item_name"]!.HeaderText = "สินค้า" + Environment.NewLine + "0";
                            dataGridView_trans.Columns["item_qty"]!.HeaderText = "จำนวน" + Environment.NewLine + "0";
                            dataGridView_trans.Columns["item_unit"]!.HeaderText = "";
                            dataGridView_trans.Columns["item_price_sum"]!.HeaderText = "มูลค่า" + Environment.NewLine + "0.00";
                            dataGridView_trans.Columns["dis_pro"]!.HeaderText = "ลดโปร" + Environment.NewLine + "0.00";
                            dataGridView_trans.Columns["dis_member"]!.HeaderText = "ลดสมาชิก" + Environment.NewLine + "0.00";
                            dataGridView_trans.Columns["dis_custom"]!.HeaderText = "ลดกำหนด" + Environment.NewLine + "0.00";
                            dataGridView_trans.Columns["dis_point"]!.HeaderText = "ลดแต้ม" + Environment.NewLine + "0.00";
                            dataGridView_trans.Columns["dis_round"]!.HeaderText = "ลดปัดเศษ" + Environment.NewLine + "0.00";
                            dataGridView_trans.Columns["price_net"]!.HeaderText = "มูลค่าสุทธิ" + Environment.NewLine + "0.00";
                            dataGridView_trans.Columns["price_non_vat"]!.HeaderText = "สินค้าไม่มีภาษี" + Environment.NewLine + "0.00";
                            dataGridView_trans.Columns["price_vat"]!.HeaderText = "หักภาษี" + Environment.NewLine + "0.00";
                            dataGridView_trans.Columns["vat"]!.HeaderText = "ภาษี" + Environment.NewLine + "0.00";

                            button_excel.Visible = true;

                            dataGridView_trans.ScrollBars = ScrollBars.None;

                            dataGridView_trans.Columns["item_price_sum"]!.Visible = false;
                            dataGridView_trans.Columns["dis_pro"]!.Visible = false;
                            dataGridView_trans.Columns["dis_member"]!.Visible = false;
                            dataGridView_trans.Columns["dis_custom"]!.Visible = false;
                            dataGridView_trans.Columns["dis_point"]!.Visible = false;
                            dataGridView_trans.Columns["dis_round"]!.Visible = false;
                            dataGridView_trans.Columns["price_non_vat"]!.Visible = false;
                            dataGridView_trans.Columns["price_vat"]!.Visible = false;
                            dataGridView_trans.Columns["vat"]!.Visible = false;

                            dataGridView_trans.Enabled = false;

                          
                            backgroundWorker_report.RunWorkerAsync();
                        }
                        else
                        {
                            dataGridView_trans.Columns["NO"]!.HeaderText = "";
                            dataGridView_trans.Columns["trx_no"]!.HeaderText = "";
                            dataGridView_trans.Columns["item_time"]!.HeaderText = "";
                            dataGridView_trans.Columns["item_barcode"]!.HeaderText = "";
                            dataGridView_trans.Columns["item_name"]!.HeaderText = "";
                            dataGridView_trans.Columns["item_qty"]!.HeaderText = "";
                            dataGridView_trans.Columns["item_unit"]!.HeaderText = "";
                            dataGridView_trans.Columns["item_price_sum"]!.HeaderText = "";
                            dataGridView_trans.Columns["dis_pro"]!.HeaderText = "";
                            dataGridView_trans.Columns["dis_member"]!.HeaderText = "";
                            dataGridView_trans.Columns["dis_custom"]!.HeaderText = "";
                            dataGridView_trans.Columns["dis_point"]!.HeaderText = "";
                            dataGridView_trans.Columns["dis_round"]!.HeaderText = "";
                            dataGridView_trans.Columns["price_net"]!.HeaderText = "";
                            dataGridView_trans.Columns["price_non_vat"]!.HeaderText = "";
                            dataGridView_trans.Columns["price_vat"]!.HeaderText = "";
                            dataGridView_trans.Columns["vat"]!.HeaderText = "";

                            button_excel.Visible = false;

                          //  Class_Parameter.runbackground = false;
                          //  dataGridView_item.Enabled = true;

                        }
                    }
                }
                textBox_search.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void backgroundWorker_report_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                double round = 0, p = 0, d_pro = 0, d_member = 0, d_custom = 0, d_point = 0, d_round = 0, p_net = 0, p_vat = 0, v_set = 0, v = 0;
                int count_trx_no = 0, count_item_barcode = 0, count_item_name = 0;
                double count_item_qty = 0;
                int count_no = 0;
              
                List<string> set_trx_no = new List<string>();
                List<string> set_item_barcode = new List<string>();
                List<string> set_item_name = new List<string>();
                List<string> set_item_qty = new List<string>();
                worker_trans = (BackgroundWorker)sender;
                for (int i = 0; i < dt_trans.Rows.Count; i++)
                {

                    // ตรวจสอบว่าผู้ใช้กดปุ่ม Cancel หรือยังในทุกๆ รอบของลูป
                    if (worker_trans.CancellationPending)
                    {
                        e.Cancel = true; // บอกระบบว่างานนี้จบลงเพราะถูกยกเลิก
                        break;           // ออกจาก For Loop ทันที
                    }

                    round = Convert.ToDouble(Convert.ToDouble(dt_trans.Rows[i]["item_price_sum"]).ToString("0.00")) -
                   Convert.ToDouble(Convert.ToDouble(dt_trans.Rows[i]["dis_pro"]).ToString("0.00")) -
                   Convert.ToDouble(Convert.ToDouble(dt_trans.Rows[i]["dis_member"]).ToString("0.00")) -
                   Convert.ToDouble(Convert.ToDouble(dt_trans.Rows[i]["dis_custom"]).ToString("0.00")) -
                   Convert.ToDouble(Convert.ToDouble(dt_trans.Rows[i]["dis_point"]).ToString("0.00")) -
                   Convert.ToDouble(Convert.ToDouble(dt_trans.Rows[i]["price_net"]).ToString("0.00"));
                   
                    // ถ้าสินค้าภาษี
                    if (Convert.ToDouble(dt_trans.Rows[i]["price_vat"]) > 0)
                    {
                        v = Convert.ToDouble(dt_trans.Rows[i]["price_net"]) - Convert.ToDouble(dt_trans.Rows[i]["price_vat"]);

                        dataGridView_trans.Columns["vat"]!.HeaderText = "ภาษี" + Environment.NewLine +
                        (v_set += v).ToString("#,##0.##");
                    }
                    else
                    {
                        v = 0;
                    }
                    count_no ++;
                    dataGridView_trans.Rows.Add("",
                        count_no,
                        dt_trans.Rows[i]["trx_no"].ToString()!,
                        dt_trans.Rows[i]["time"].ToString()!,
                        dt_trans.Rows[i]["item_barcode"].ToString()!,
                        dt_trans.Rows[i]["item_name"].ToString()!,
                        Convert.ToDouble(dt_trans.Rows[i]["item_qty"]).ToString("#,##0.###"),
                        dt_trans.Rows[i]["item_unit"].ToString()!,
                        Convert.ToDouble(dt_trans.Rows[i]["item_price_sum"]).ToString("#,##0.##"),
                        Convert.ToDouble(dt_trans.Rows[i]["dis_pro"]).ToString("#,##0.##"),
                        Convert.ToDouble(dt_trans.Rows[i]["dis_member"]).ToString("#,##0.##"),
                        Convert.ToDouble(dt_trans.Rows[i]["dis_custom"]).ToString("#,##0.##"),
                        Convert.ToDouble(dt_trans.Rows[i]["dis_point"]).ToString("#,##0.##"),
                        round < 0 ? "0" : round.ToString("#,##0.##"),
                        Convert.ToDouble(dt_trans.Rows[i]["price_net"]).ToString("#,##0.##"),
                        Convert.ToDouble(dt_trans.Rows[i]["price_non_vat"]).ToString("#,##0.##"),
                      //  Convert.ToDouble(dt_trans.Rows[i]["price_vat"]).ToString("#,##0.##"),
                      Convert.ToDouble(dt_trans.Rows[i]["price_vat"]) > 0 ? Convert.ToDouble(dt_trans.Rows[i]["price_vat"]).ToString("#,##0.##") : Convert.ToDouble(dt_trans.Rows[i]["price_non_vat"]).ToString("#,##0.##"),
                        v.ToString("#,##0.##"),
                        ""
                        );
                    // no
                    dataGridView_trans.Columns["NO"]!.HeaderText =  Environment.NewLine + count_no.ToString("#,##0")+"/"+ dt_trans.Rows.Count.ToString("#,##0");
                    // จำนวนบิล
                    if (!set_trx_no.Contains(dt_trans.Rows[i]["trx_no"].ToString()!))
                    {
                        set_trx_no.Add(dt_trans.Rows[i]["trx_no"].ToString()!);
                        count_trx_no++;
                        dataGridView_trans.Columns["trx_no"]!.HeaderText = "ใบเสร็จ" + Environment.NewLine + count_trx_no.ToString("#,##0");
                    }
                    // จำนวนบาร์โค้ด
                    if (!set_item_barcode.Contains(dt_trans.Rows[i]["item_barcode"].ToString()!))
                    {
                        set_item_barcode.Add(dt_trans.Rows[i]["item_barcode"].ToString()!);
                        count_item_barcode++;
                        dataGridView_trans.Columns["item_barcode"]!.HeaderText = "บาร์โค้ด" + Environment.NewLine + count_item_barcode.ToString("#,##0");

                    }
                    // จำนวนชื่อสินค้า
                    if (!set_item_name.Contains(dt_trans.Rows[i]["item_name"].ToString()!))
                    {
                        set_item_name.Add(dt_trans.Rows[i]["item_name"].ToString()!);
                        count_item_name++;
                        dataGridView_trans.Columns["item_name"]!.HeaderText = "สินค้า" + Environment.NewLine + count_item_name.ToString("#,##0");

                    }
                    // จำนวนสินค้า

                    count_item_qty += Convert.ToDouble(dt_trans.Rows[i]["item_qty"]);
                    dataGridView_trans.Columns["item_qty"]!.HeaderText = "จำนวน" + Environment.NewLine + count_item_qty.ToString("#,##0.###");

                    

                    dataGridView_trans.Columns["item_price_sum"]!.HeaderText = "มูลค่า" + Environment.NewLine +
                    (p += Convert.ToDouble(dt_trans.Rows[i]["item_price_sum"])).ToString("#,##0.##");

                    dataGridView_trans.Columns["dis_pro"]!.HeaderText = "ลดโปร" + Environment.NewLine +
                   (d_pro += Convert.ToDouble(dt_trans.Rows[i]["dis_pro"])).ToString("#,##0.##");

                    dataGridView_trans.Columns["dis_member"]!.HeaderText = "ลดสมาชิก" + Environment.NewLine +
                    (d_member += Convert.ToDouble(dt_trans.Rows[i]["dis_member"])).ToString("#,##0.##");

                    dataGridView_trans.Columns["dis_custom"]!.HeaderText = "ลดกำหนด" + Environment.NewLine +
                    (d_custom += Convert.ToDouble(dt_trans.Rows[i]["dis_custom"])).ToString("#,##0.##");

                    dataGridView_trans.Columns["dis_point"]!.HeaderText = "ลดแต้ม" + Environment.NewLine +
                    (d_point += Convert.ToDouble(dt_trans.Rows[i]["dis_point"])).ToString("#,##0.##");                   

                    dataGridView_trans.Columns["price_net"]!.HeaderText = "มูลค่าสุทธิ" + Environment.NewLine +
                    (p_net += Convert.ToDouble(dt_trans.Rows[i]["price_net"])).ToString("#,##0.##");

                    d_round = p - d_pro - d_member - d_custom - d_point - p_net;
                    dataGridView_trans.Columns["dis_round"]!.HeaderText = "ปัดเศษ" + Environment.NewLine +                  
                    (d_round < 0 ? 0 : d_round).ToString("#,##0.##");

                    dataGridView_trans.Columns["price_vat"]!.HeaderText = "หักภาษี" + Environment.NewLine +
                    (p_vat += Convert.ToDouble(dt_trans.Rows[i]["price_net"]) - v).ToString("#,##0.##");

                    if (Convert.ToDouble(dt_trans.Rows[i]["item_price_sum"]).ToString("#,##0.##") != Convert.ToDouble(dt_trans.Rows[i]["price_net"]).ToString("#,##0.##"))
                    {
                        if (!dataGridView_trans.Columns["item_price_sum"]!.Visible)
                        { dataGridView_trans.Columns["item_price_sum"]!.Visible = true; }


                        if (Convert.ToDouble(dt_trans.Rows[i]["dis_pro"]) > 0 && !dataGridView_trans.Columns["dis_pro"]!.Visible)
                        { dataGridView_trans.Columns["dis_pro"]!.Visible = true; }

                        if (Convert.ToDouble(dt_trans.Rows[i]["dis_member"]) > 0 && !dataGridView_trans.Columns["dis_member"]!.Visible)
                        { dataGridView_trans.Columns["dis_member"]!.Visible = true; }

                        if (Convert.ToDouble(dt_trans.Rows[i]["dis_custom"]) > 0 && !dataGridView_trans.Columns["dis_custom"]!.Visible)
                        { dataGridView_trans.Columns["dis_custom"]!.Visible = true; }

                        if (Convert.ToDouble(dt_trans.Rows[i]["dis_point"]) > 0 && !dataGridView_trans.Columns["dis_point"]!.Visible)
                        { dataGridView_trans.Columns["dis_point"]!.Visible = true; }

                        if (round > 0 && !dataGridView_trans.Columns["dis_round"]!.Visible)
                        { dataGridView_trans.Columns["dis_round"]!.Visible = true; }
                    }
                    if (Convert.ToDouble(dt_trans.Rows[i]["price_vat"]) > 0 && !dataGridView_trans.Columns["price_vat"]!.Visible)
                    {
                        dataGridView_trans.Columns["price_vat"]!.Visible = true;
                        dataGridView_trans.Columns["vat"]!.Visible = true;
                    }

                    dataGridView_trans.ClearSelection();
                }

            }
            catch (Exception ex)
            {
                // MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void backgroundWorker_report_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                dataGridView_trans.ScrollBars = ScrollBars.Both;
                dataGridView_trans.Enabled = true;

            }
            catch (Exception ex)
            {
                 MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button_sort_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView_trans.RowCount > 0)
                {
                    
                    if (sort == "desc")
                    {
                        sort = "asc";
                        button_sort.Image = Class_Image.resizeImage(Ppos.Properties.Resources.adjustDown, new Size(35, 45));
                    }
                    else
                    {
                        sort = "desc";
                        button_sort.Image = Class_Image.resizeImage(Ppos.Properties.Resources.adjustUp, new Size(35, 45));
                    }
                    if (backgroundWorker_report.IsBusy)
                    {
                        backgroundWorker_report.CancelAsync();
                        while (backgroundWorker_report.IsBusy)
                        {
                            // ป้องกัน UI ค้างระหว่างรอ Thread ปิดตัว
                            System.Windows.Forms.Application.DoEvents();
                        }
                    }

                    count_set_trans = 0;
                    dataGridView_trans.Rows.Clear();
                    if (!timer_date.Enabled)
                    {
                        timer_date.Start();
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
                    // dataGridView_trans.Rows.Clear();
                    search_trans();

                }
            }
            catch (Exception ex)
            {
                timer_date.Stop();
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void label_date_Click(object sender, EventArgs e)
        {
            try
            {
                Label label_date = (Label)sender;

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
                            search_trans();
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
                            search_trans();
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void textBox_search_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    textBox_search.SelectAll();
                }
            }
            catch
            {

            }
        }
        private void button_back_date_Click(object sender, EventArgs e)
        {
            try
            {
                Button button = (Button)sender;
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


                if (backgroundWorker_report.IsBusy)
                {
                    backgroundWorker_report.CancelAsync();
                    while (backgroundWorker_report.IsBusy)
                    {
                        // ป้องกัน UI ค้างระหว่างรอ Thread ปิดตัว
                        System.Windows.Forms.Application.DoEvents();
                    }
                }
                count_set_trans = 0;
                dataGridView_trans.Rows.Clear();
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
                Button button = (Button)sender;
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


                if (backgroundWorker_report.IsBusy)
                {
                    backgroundWorker_report.CancelAsync();
                    while (backgroundWorker_report.IsBusy)
                    {
                        // ป้องกัน UI ค้างระหว่างรอ Thread ปิดตัว
                        System.Windows.Forms.Application.DoEvents();
                    }
                }
                count_set_trans = 0;
                dataGridView_trans.Rows.Clear();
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
        private void button_excel_Click(object sender, EventArgs e)
        {
            try
            {
                if (backgroundWorker_excel.IsBusy)
                {
                    return;
                }
                dataGridView_trans.Focus();
                if (dataGridView_trans.RowCount > 0)
                {
                    using (SaveFileDialog saveFileDialoge = new SaveFileDialog())
                    {
                        saveFileDialoge.FileName = "รายงานขายสินค้า (" + currentDate_from.ToString("dd-MM-yyyy") + " ถึง " + currentDate_to.ToString("dd-MM-yyyy") + ")";
                        saveFileDialoge.DefaultExt = ".Xlsx";
                        saveFileDialoge.Filter = "Xlsx|*.Xlsx";
                        saveFileDialoge.Title = "บันทึกไฟล์สินค้า";
                        saveFileDialoge.OverwritePrompt = false;

                        if (saveFileDialoge.ShowDialog(this) == DialogResult.OK)
                        {
                            path_load = Class_FileHelper.GetUniqueFilePath(Path.GetDirectoryName(saveFileDialoge.FileName)!, Path.GetFileName(saveFileDialoge.FileName));

                            dataGridView_trans.Focus();

                            tableLayoutPanel_top.Enabled = false;

                           // dataGridView_item.Enabled = false;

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
        // สรรหาฟังก์ชันจากภายนอกมาช่วยดึง Process ID ของหน้าต่าง Excel
        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
        private void backgroundWorker_excel_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {

                worker_excel = (BackgroundWorker)sender;
                // 2. ประกาศตัวแปร COM Objects
                Excel.Application App = new Excel.Application();
                Excel.Workbooks workbooks = App.Workbooks;
                Excel.Workbook workbook = workbooks.Add(Type.Missing);
                Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];

                uint excelProcessId = 0;
                GetWindowThreadProcessId((IntPtr)App.Hwnd, out excelProcessId);
                try
                {

                    worksheet.Name = "ขายสินค้า";

                    worksheet.Columns[1].ColumnWidth = 30;

                    worksheet.Rows[1].Font.Size = 14;
                    worksheet.Rows[1].Font.Bold = true;

                    worksheet.Cells[1, 1] = " ใบเสร็จ ";
                    worksheet.Cells[1, 1].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[1].NumberFormat = "@";

                    worksheet.Cells[1, 2] = " เวลา ";
                    worksheet.Cells[1, 2].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[2].NumberFormat = "@";

                    worksheet.Cells[1, 3] = " บาร์โค้ด ";
                    worksheet.Cells[1, 3].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[3].NumberFormat = "@";

                    worksheet.Cells[1, 4] = " สินค้า ";
                    worksheet.Cells[1, 4].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[4].NumberFormat = "@";

                    worksheet.Cells[1, 5] = " จำนวน ";
                    worksheet.Cells[1, 5].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[5].NumberFormat = "General";

                    worksheet.Cells[1, 6] = " หน่วย ";
                    worksheet.Cells[1, 6].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[6].NumberFormat = "@";

                    worksheet.Cells[1, 7] = " ราคาต่อหน่วย ";
                    worksheet.Cells[1, 7].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[7].NumberFormat = "General";

                    worksheet.Cells[1, 8] = " มูลค่า ";
                    worksheet.Cells[1, 8].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[8].NumberFormat = "General";

                    worksheet.Cells[1, 9] = " ส่วนลดโปรโมชั่น ";
                    worksheet.Cells[1, 9].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[9].NumberFormat = "General";

                    worksheet.Cells[1, 10] = " ส่วนลดสมาชิก ";
                    worksheet.Cells[1, 10].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[10].NumberFormat = "General";

                    worksheet.Cells[1, 11] = " ส่วนลดกำหนด ";
                    worksheet.Cells[1, 11].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[11].NumberFormat = "General";

                    worksheet.Cells[1, 12] = " ส่วนลดแต้มสมาชิก ";
                    worksheet.Cells[1, 12].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[12].NumberFormat = "General";

                    worksheet.Cells[1, 13] = " ส่วนลดปัดเศษ ";
                    worksheet.Cells[1, 13].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[13].NumberFormat = "General";

                    worksheet.Cells[1, 14] = " มูลค่าสุทธิ ";
                    worksheet.Cells[1, 14].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[14].NumberFormat = "General";

                    worksheet.Cells[1, 15] = " หักภาษี ";
                    worksheet.Cells[1, 15].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[15].NumberFormat = "General";

                    worksheet.Cells[1, 16] = " ภาษี ";
                    worksheet.Cells[1, 16].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[16].NumberFormat = "General";

                    worksheet.Activate();
                    worksheet.Application.ActiveWindow.SplitRow = 1;
                    worksheet.Application.ActiveWindow.FreezePanes = true;

                    // สร้างเส้น                
                    Excel.Range rangeAllBorders = worksheet.Range[worksheet.Cells[1, 1], worksheet.Cells[1, 16]];
                    rangeAllBorders.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    rangeAllBorders.Borders.Weight = Excel.XlBorderWeight.xlThin;
                    rangeAllBorders.Borders.Color = ColorTranslator.ToOle(Color.Black);

                    // เริ่มใส่ข้อมูล
                    using (SQLiteConnection con_sqlite = new SQLiteConnection(Form_Login.sqlite_path))
                    {
                        con_sqlite.Open();
                        using (SQLiteCommand cmd_sqlite = new SQLiteCommand(con_sqlite))
                        {
                            cmd_sqlite.CommandText = @"SELECT ih.trx_no,time(ib.created_date) as time,ib.item_barcode,
                                                   i.name as item_name,
                                                   sum(ib.item_qty) as item_qty,
                                                   ib.item_unit,
                                                   ib.item_price,
                                                   sum(ib.item_price_sum) as item_price_sum,
                                                   sum(ib.discount_promotion) as dis_pro,
                                                   sum(ib.discount_member) as dis_member,
                                                   sum(ib.discount_custom) as dis_custom,
                                                   sum(ib.discount_point) as dis_point,
                                                   sum(ib.discount_round) as dis_round,
                                                   sum(ib.price_net) as price_net ,
                                                   sum(ib.price_non_vat) as price_non_vat,
                                                   sum(ib.price_vat) as price_vat,
                                                   sum(ib.vat) as vat
                                                   from Invoice_Head ih 
                                                   join Invoice_Body ib on ih.trx_no = ib.trx_no and ib.void = false
                                                   join item i on i.small_barcode = ib.small_barcode 
                                                   where ih.status = 'C' ";
                            if (set_small_barcode != "")
                            {
                                cmd_sqlite.CommandText += "and ib.small_barcode = '" + set_small_barcode + "' ";
                            }


                            cmd_sqlite.CommandText += @"and date(ih.created_date) between '" + currentDate_from.ToString("yyyy-MM-dd") + @"' and '" + currentDate_to.ToString("yyyy-MM-dd") + @"' 
                                                   group by ih.trx_no,time(ib.created_date),ib.item_barcode,i.name,ib.item_unit,ib.item_price
                                                   order by ih.trx_no " + sort + " ";

                            var er = cmd_sqlite.ExecuteReader();
                            dt = new DataTable();
                            dt.Load(er);

                            if (dt.Rows.Count > 0)
                            {

                                for (int i = 0; i < dt.Rows.Count; i++)
                                {
                                    // ตรวจสอบว่าผู้ใช้กดปุ่ม Cancel หรือยังในทุกๆ รอบของลูป
                                    if (worker_excel.CancellationPending)
                                    {
                                        e.Cancel = true; // บอกระบบว่างานนี้จบลงเพราะถูกยกเลิก
                                        break;           // ออกจาก For Loop ทันที
                                    }
                                    worksheet.Cells[i + 2, 1] = dt.Rows[i]["trx_no"].ToString();
                                    worksheet.Cells[i + 2, 2] = dt.Rows[i]["time"].ToString();
                                    worksheet.Cells[i + 2, 3] = dt.Rows[i]["item_barcode"].ToString();
                                    worksheet.Cells[i + 2, 4] = dt.Rows[i]["item_name"].ToString();
                                    worksheet.Cells[i + 2, 5] = dt.Rows[i]["item_qty"].ToString();
                                    worksheet.Cells[i + 2, 6] = dt.Rows[i]["item_unit"].ToString();
                                    worksheet.Cells[i + 2, 7] = dt.Rows[i]["item_price"].ToString();
                                    worksheet.Cells[i + 2, 8] = dt.Rows[i]["item_price_sum"].ToString();
                                    worksheet.Cells[i + 2, 9] = dt.Rows[i]["dis_pro"].ToString();
                                    worksheet.Cells[i + 2, 10] = dt.Rows[i]["dis_member"].ToString();
                                    worksheet.Cells[i + 2, 11] = dt.Rows[i]["dis_custom"].ToString();
                                    worksheet.Cells[i + 2, 12] = dt.Rows[i]["dis_point"].ToString();
                                    worksheet.Cells[i + 2, 13] = dt.Rows[i]["dis_round"].ToString();
                                    worksheet.Cells[i + 2, 14] = dt.Rows[i]["price_net"].ToString();
                                    worksheet.Cells[i + 2, 15] = dt.Rows[i]["price_vat"].ToString();
                                    worksheet.Cells[i + 2, 16] = dt.Rows[i]["vat"].ToString();

                                    button_excel.Text = (((double)i + 1) * 100 / (double)dt.Rows.Count).ToString("0.00") + " %";
                                }
                            }
                        }
                    }
                    worksheet.Columns.AutoFit();

                    // 4. บันทึกไฟล์ไปยัง Path ที่ผู้ใช้เลือกจาก Dialog
                    // ลบไฟล์เก่าทิ้งก่อน (ถ้ามีชื่อซ้ำและต้องการเซฟทับโดยไม่ให้ Excel ถามแจ้งเตือน)
                    App.DisplayAlerts = false;
                    App.Visible = false; // ซ่อนหน้าต่าง Excel ไว้เบื้องหลังขณะทำงาน

                    workbook.SaveAs(path_load);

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
            catch
            {
                Class_Parameter.runbackground = false;
            }
        }
        private void backgroundWorker_excel_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            try
            {
                Class_ExcelHelper.AskAndOpenExcel(path_load);
                //   MessageBox.Show(path_load, "ดาวน์โหลดไฟล์ เรียบร้อย", MessageBoxButtons.OK, MessageBoxIcon.Information);

                button_excel.Text = "โหลด";

                tableLayoutPanel_top.Enabled = true;

                textBox_search.Enabled = true;

               // dataGridView_item.Enabled = true;

                Class_Parameter.runbackground = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Form_Report_Sale_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                // 1. ตรวจสอบว่า BackgroundWorker กำลังทำงานอยู่หรือไม่
                if (backgroundWorker_report.IsBusy)
                {
                    // 2. ส่งสัญญาณสั่งยกเลิกลูป (ทำงานร่วมกับ CancellationPending ใน DoWork)
                    backgroundWorker_report.CancelAsync();

                    // 3. เพื่อความปลอดภัยสูงสุด: วนลูปสั้นๆ รอให้ Thread ปิดตัวเองลงจริงๆ
                    // (ป้องกันไม่ให้ฟอร์มปิดตัวไปก่อนที่ Thread จะจัดการล้างข้อมูลเสร็จ)
                    while (backgroundWorker_report.IsBusy)
                    {
                        // ป้องกัน UI ค้างระหว่างรอ Thread ปิดตัว
                        System.Windows.Forms.Application.DoEvents();
                    }
                }
                // 1. ตรวจสอบว่า BackgroundWorker กำลังทำงานอยู่หรือไม่
                if (backgroundWorker_excel.IsBusy)
                {
                    // 2. ส่งสัญญาณสั่งยกเลิกลูป (ทำงานร่วมกับ CancellationPending ใน DoWork)
                    backgroundWorker_excel.CancelAsync();

                    // 3. เพื่อความปลอดภัยสูงสุด: วนลูปสั้นๆ รอให้ Thread ปิดตัวเองลงจริงๆ
                    // (ป้องกันไม่ให้ฟอร์มปิดตัวไปก่อนที่ Thread จะจัดการล้างข้อมูลเสร็จ)
                    while (backgroundWorker_excel.IsBusy)
                    {
                        // ป้องกัน UI ค้างระหว่างรอ Thread ปิดตัว
                        System.Windows.Forms.Application.DoEvents();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void label_date_MouseEnter(object sender, EventArgs e)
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
        private void label_date_MouseLeave(object sender, EventArgs e)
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
        private void dataGridView_item_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                // ตรวจสอบว่าเมาส์ชี้อยู่ในแถวที่มีข้อมูล (ไม่ใช่แถวหัวคอลัมน์ Index -1)
                if (e.RowIndex >= 0)
                {
                    //  dataGridView_item.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(230, 255, 230); // สีที่ต้องการตอนชี้
                    dataGridView_item.Rows[e.RowIndex].DefaultCellStyle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold); // สีที่ต้องการตอนชี้

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dataGridView_item_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    //  dataGridView_item.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White; // สีที่ต้องการตอนไม่ชี้
                    dataGridView_item.Rows[e.RowIndex].DefaultCellStyle.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular); // สีที่ต้องการตอนชี้

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dataGridView_trans_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                // ตรวจสอบว่าเมาส์ชี้อยู่ในแถวที่มีข้อมูล (ไม่ใช่แถวหัวคอลัมน์ Index -1)
                if (e.RowIndex >= 0)
                {
                    dataGridView_trans.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black; // สีที่ต้องการตอนชี้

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
                    dataGridView_trans.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.DimGray; // สีที่ต้องการตอนชี้

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button_sort_MouseEnter(object sender, EventArgs e)
        {
            try
            {
                if (sort == "desc")
                {
                    button_sort.Image = Class_Image.resizeImage(Ppos.Properties.Resources.adjustUp, new Size(35, 45));
                }
                else
                {
                    button_sort.Image = Class_Image.resizeImage(Ppos.Properties.Resources.adjustDown, new Size(35, 45));
                }
            }
            catch
            {

            }
        }
        private void button_sort_MouseLeave(object sender, EventArgs e)
        {
            try
            {
                if (sort == "desc")
                {
                    button_sort.Image = Class_Image.resizeImage(Ppos.Properties.Resources.adjustUp, new Size(30, 40));
                }
                else
                {
                    button_sort.Image = Class_Image.resizeImage(Ppos.Properties.Resources.adjustDown, new Size(30, 40));
                }
            }
            catch
            {

            }
        }
       
    }
}
