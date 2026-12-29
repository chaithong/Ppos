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
    public partial class Form_Report_Profit : Form
    {
        string set_item_total, set_code = "";
        string path_load;
        int set_search = 5, count_set_search = 0;
        int set_trans = 5, count_set_trans = 0;
        DataTable dt_trans, dt;
        string sort = "desc";
        int Limit = 20, Limit_trans = 0; // จำนวนแสดงผล
        int count_no = 0;
        DateTime currentDate_from = DateTime.Now, currentDate_to = DateTime.Now;
        BackgroundWorker worker_trans, worker_excel;
        public Form_Report_Profit()
        {
            InitializeComponent();
            try
            {
                this.DoubleBuffered = true;
                // ปรับขนาด tablelayoutpanel_back
                new TableLayoutResizer(tableLayoutPanel_back, this);

                dataGridView_trans.Columns["price_net"]!.DefaultCellStyle.BackColor = Color.FromArgb(200, 255, 200);
                dataGridView_trans.Columns["cost"]!.DefaultCellStyle.BackColor = Color.FromArgb(160, 255, 160);
                  dataGridView_trans.Columns["profit"]!.DefaultCellStyle.BackColor = Color.FromArgb(128, 255, 128);

                /*  dataGridView_trans.Columns["no"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                  dataGridView_trans.Columns["date"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                  dataGridView_trans.Columns["time"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                  dataGridView_trans.Columns["item_barcode"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                  dataGridView_trans.Columns["item_name"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                  dataGridView_trans.Columns["item_type"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
                  dataGridView_trans.Columns["item_qty"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
                  dataGridView_trans.Columns["item_cost"]!.DefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);*/

                  dataGridView_trans.Columns["no"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                  dataGridView_trans.Columns["item_name"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                  dataGridView_trans.Columns["item_qty"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                  dataGridView_trans.Columns["item_unit"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                  dataGridView_trans.Columns["price_sum"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                  dataGridView_trans.Columns["discount"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                  dataGridView_trans.Columns["price_net"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                dataGridView_trans.Columns["cost"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;
                dataGridView_trans.Columns["profit"]!.HeaderCell.Style.WrapMode = DataGridViewTriState.True;

                dataGridView_trans.Columns["no"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomCenter;
                dataGridView_trans.Columns["item_name"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomCenter;
                dataGridView_trans.Columns["item_qty"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomRight;
                dataGridView_trans.Columns["item_unit"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomRight;
                dataGridView_trans.Columns["price_sum"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomRight;
                dataGridView_trans.Columns["discount"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomRight;
                dataGridView_trans.Columns["price_net"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomRight;
                dataGridView_trans.Columns["cost"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomRight;
                dataGridView_trans.Columns["profit"]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.BottomRight;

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

        private void Form_Report_Profit_Load(object sender, EventArgs e)
        {
            try
            {
                search();
                search_trans();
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
                                if (dt.Rows[i]["code"].ToString() == set_code)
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
                    if (dataGridView_item.Rows[e.RowIndex].Cells["code"].Value!.ToString() != set_code)
                    {
                        set_code = dataGridView_item.Rows[e.RowIndex].Cells["code"].Value!.ToString()!;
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
                        set_code = "";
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
                        cmd_sqlite.CommandText = @"SELECT i.code,i.name,
                                                   sum(p.qty) as qty,
                                                   i.small_unit as unit,
                                                   sum(p.price_sum) as price_sum,
                                                   sum(p.price_sum) - sum(p.price_net) as discount,
                                                   sum(p.price_net) as price_net,
                                                   sum(c.cost) as cost,
                                                   sum(p.price_net) - sum(c.cost) as profit
                                                   from(
                                                   SELECT date(ih.created_date) as date,ih.trx_no ,ib.item_code ,
                                                   sum(ib.item_qty*ib.qty_small) as qty,
                                                   sum(ib.item_price_sum) as price_sum,
                                                   sum(ib.price_net) as price_net
                                                   from Invoice_Head ih
                                                   join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false
                                                   where ih.status = 'C'
                                                   GROUP by date(ih.created_date),ih.trx_no ,ib.item_code ) p
                                                   join(
                                                   SELECT date(t.created_date) as date,t.trans_desc ,t.item_code ,sum(abs(t.small_qty) * t.small_cost) as cost
                                                   from Transactions t 
                                                   where t.trans_desc <> '' and t.small_qty < 0 
                                                   group by date(t.created_date),t.trans_desc ,t.item_code ) c 
                                                   on c.date = p.date 
                                                   and c.trans_desc = p.trx_no
                                                   and c.item_code = p.item_code
                                                   join Item i on i.code = c.item_code
                                                   where p.price_net > 0 ";
                        if (set_code != "")
                        {
                            cmd_sqlite.CommandText += "and i.code = '" + set_code + "' ";
                        }


                        cmd_sqlite.CommandText += @"and c.date between '" + currentDate_from.ToString("yyyy-MM-dd") + @"' and '" + currentDate_to.ToString("yyyy-MM-dd") + @"' 
                                                    group by i.code,i.name,i.small_unit order by profit " + sort  +" ";

                        if (Limit_trans > 0)
                        {
                            cmd_sqlite.CommandText += "limit " + Limit_trans;
                        }

                           var er = cmd_sqlite.ExecuteReader();
                        
                            dt_trans = new DataTable();
                            dt_trans.Load(er);

                      

                        tableLayoutPanel_top.Enabled = true;

                      
                        if (dt_trans.Rows.Count > 0)
                        {
       
                            dataGridView_trans.Columns["no"]!.HeaderText = "0/0";
                            dataGridView_trans.Columns["item_name"]!.HeaderText = "สินค้า"+Environment.NewLine+"0";
                            dataGridView_trans.Columns["item_qty"]!.HeaderText = "จำนวน" + Environment.NewLine + "0";
                            dataGridView_trans.Columns["item_unit"]!.HeaderText = "";
                            dataGridView_trans.Columns["price_sum"]!.HeaderText = "ราคา" + Environment.NewLine + "0";
                            dataGridView_trans.Columns["discount"]!.HeaderText = "ส่วนลด" + Environment.NewLine + "0";
                            dataGridView_trans.Columns["price_net"]!.HeaderText = "ราคาขาย" + Environment.NewLine + "0";
                            dataGridView_trans.Columns["cost"]!.HeaderText = "ต้นทุน" + Environment.NewLine + "0";
                            dataGridView_trans.Columns["profit"]!.HeaderText = "กำไร" + Environment.NewLine + "0";

                            dataGridView_trans.Columns["price_sum"]!.Visible = false;
                            dataGridView_trans.Columns["discount"]!.Visible = false;

                            button_excel.Visible = true;

                            dataGridView_trans.ScrollBars = ScrollBars.None;

                            dataGridView_trans.Enabled = false;
                    
                            backgroundWorker_report.RunWorkerAsync();
                        }
                        else
                        {
                           
                            dataGridView_trans.Columns["no"]!.HeaderText = "";
                            dataGridView_trans.Columns["item_name"]!.HeaderText = "";
                            dataGridView_trans.Columns["item_qty"]!.HeaderText = "";
                            dataGridView_trans.Columns["item_unit"]!.HeaderText = "";
                            dataGridView_trans.Columns["price_sum"]!.HeaderText = "";
                            dataGridView_trans.Columns["discount"]!.HeaderText = "";
                            dataGridView_trans.Columns["price_net"]!.HeaderText = "";
                            dataGridView_trans.Columns["cost"]!.HeaderText = "";
                            dataGridView_trans.Columns["profit"]!.HeaderText = "";
                           
                            button_excel.Visible = false;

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

        private void timer_date_Tick(object sender, EventArgs e)
        {
            try
            {
                count_set_trans++;
                if (count_set_trans >= set_trans)
                {
                    count_set_trans = 0;
                    timer_date.Stop();
                    search_trans();

                }
            }
            catch (Exception ex)
            {
                timer_date.Stop();
                MessageBox.Show(ex.Message, "Error !!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void backgroundWorker_report_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                worker_trans = (BackgroundWorker)sender;
                double sum_qty = 0, sum_price = 0, sum_discount = 0, sum_price_net = 0, sum_cost = 0, sum_profit = 0;
                count_no = 0;
                for (int i = 0; i < dt_trans.Rows.Count; i++)
                {

                    // ตรวจสอบว่าผู้ใช้กดปุ่ม Cancel หรือยังในทุกๆ รอบของลูป
                    if (worker_trans.CancellationPending)
                    {
                        e.Cancel = true; // บอกระบบว่างานนี้จบลงเพราะถูกยกเลิก
                        break;           // ออกจาก For Loop ทันที
                    }
                    count_no++;
                    dataGridView_trans.Rows.Add("",
                        count_no,
                        dt_trans.Rows[i]["code"].ToString()!,
                        dt_trans.Rows[i]["name"].ToString()!,
                        Convert.ToDouble(dt_trans.Rows[i]["qty"]).ToString("#,##0.###")!,
                        dt_trans.Rows[i]["unit"].ToString()!,
                        Convert.ToDouble(dt_trans.Rows[i]["price_sum"]).ToString("#,##0.##"),
                        Convert.ToDouble(dt_trans.Rows[i]["discount"]).ToString("#,##0.##"),
                        Convert.ToDouble(dt_trans.Rows[i]["price_net"]).ToString("#,##0.##"),
                        Convert.ToDouble(dt_trans.Rows[i]["cost"]).ToString("#,##0.##"),
                        Convert.ToDouble(dt_trans.Rows[i]["profit"]).ToString("#,##0.##"),
                        ""
                        );

                    dataGridView_trans.Columns["no"]!.HeaderText = Environment.NewLine + count_no.ToString("#,##0") + "/" + dt_trans.Rows.Count.ToString("#,##0");

                    dataGridView_trans.Columns["item_name"]!.HeaderText = "สินค้า"+Environment.NewLine + count_no.ToString("#,##0");

                    sum_qty += Convert.ToDouble(dt_trans.Rows[i]["qty"]);
                    dataGridView_trans.Columns["item_qty"]!.HeaderText = "จำนวน" +Environment.NewLine + sum_qty.ToString("#,##0.###");

                    sum_price += Convert.ToDouble(dt_trans.Rows[i]["price_sum"]);
                    dataGridView_trans.Columns["price_sum"]!.HeaderText = "ราคา" + Environment.NewLine + sum_price.ToString("#,##0.##");

                    sum_discount += Convert.ToDouble(dt_trans.Rows[i]["discount"]);
                    dataGridView_trans.Columns["discount"]!.HeaderText = "ส่วนลด" + Environment.NewLine + sum_discount.ToString("#,##0.##");

                    sum_price_net += Convert.ToDouble(dt_trans.Rows[i]["price_net"]);
                    dataGridView_trans.Columns["price_net"]!.HeaderText = "ราคาขาย" + Environment.NewLine + sum_price_net.ToString("#,##0.##");

                    sum_cost += Convert.ToDouble(dt_trans.Rows[i]["cost"]);
                    dataGridView_trans.Columns["cost"]!.HeaderText = "ต้นทุน" + Environment.NewLine + sum_cost.ToString("#,##0.##");

                    sum_profit += Convert.ToDouble(dt_trans.Rows[i]["profit"]);
                    dataGridView_trans.Columns["profit"]!.HeaderText = "กำไร" + Environment.NewLine + sum_profit.ToString("#,##0.##");

                    if(sum_discount >0)
                    {
                        if(!dataGridView_trans.Columns["price_sum"]!.Visible)
                        {
                            dataGridView_trans.Columns["price_sum"]!.Visible = true;
                            dataGridView_trans.Columns["discount"]!.Visible = true;
                        }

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
                        saveFileDialoge.FileName = "รายงานขายกำไร ("+ currentDate_from.ToString("dd-MM-yyyy") + " ถึง "+ currentDate_to.ToString("dd-MM-yyyy") + ")";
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

                    worksheet.Name = "กำไร " + currentDate_from.ToString("dd-MM-yyyy") + " ถึง " + currentDate_to.ToString("dd-MM-yyyy") ;

                    worksheet.Columns[1].ColumnWidth = 30;

                    worksheet.Rows[1].Font.Size = 14;
                    worksheet.Rows[1].Font.Bold = true;

                    worksheet.Cells[1, 1] = " สินค้า ";
                    worksheet.Cells[1, 1].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[1].NumberFormat = "@";

                    worksheet.Cells[1, 2] = " จำนวน ";
                    worksheet.Cells[1, 2].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[2].NumberFormat = "General";

                    worksheet.Cells[1, 3] = " หน่วย ";
                    worksheet.Cells[1, 3].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[3].NumberFormat = "@";

                    worksheet.Cells[1, 4] = " ราคาขาย ";
                    worksheet.Cells[1, 4].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[4].NumberFormat = "General";

                    worksheet.Cells[1, 5] = " ส่วนลด ";
                    worksheet.Cells[1, 5].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[5].NumberFormat = "General";

                    worksheet.Cells[1, 6] = " ราคาขายสุทธิ ";
                    worksheet.Cells[1, 6].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[6].NumberFormat = "General";

                    worksheet.Cells[1, 7] = " ต้นทุน ";
                    worksheet.Cells[1, 7].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[7].NumberFormat = "General";

                    worksheet.Cells[1, 8] = " กำไร ";
                    worksheet.Cells[1, 8].Interior.Color = ColorTranslator.ToOle(Color.Silver);
                    worksheet.Columns[8].NumberFormat = "General";        

                    worksheet.Activate();
                    worksheet.Application.ActiveWindow.SplitRow = 1;
                    worksheet.Application.ActiveWindow.FreezePanes = true;

                    // สร้างเส้น                
                    Excel.Range rangeAllBorders = worksheet.Range[worksheet.Cells[1, 1], worksheet.Cells[1, 8]];
                    rangeAllBorders.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                    rangeAllBorders.Borders.Weight = Excel.XlBorderWeight.xlThin;
                    rangeAllBorders.Borders.Color = ColorTranslator.ToOle(Color.Black);

                    // เริ่มใส่ข้อมูล
                    using (SQLiteConnection con_sqlite = new SQLiteConnection(Form_Login.sqlite_path))
                    {
                        con_sqlite.Open();
                        using (SQLiteCommand cmd_sqlite = new SQLiteCommand(con_sqlite))
                        {
                            cmd_sqlite.CommandText = @"SELECT i.name,
                                                   sum(p.qty) as qty,
                                                   i.small_unit as unit,
                                                   sum(p.price_sum) as price_sum,
                                                   sum(p.price_sum) - sum(p.price_net) as discount,
                                                   sum(p.price_net) as price_net,
                                                   sum(c.cost) as cost,
                                                   sum(p.price_net) - sum(c.cost) as profit
                                                   from(
                                                   SELECT date(ih.created_date) as date,ih.trx_no ,ib.item_code ,
                                                   sum(ib.item_qty*ib.qty_small) as qty,
                                                   sum(ib.item_price_sum) as price_sum,
                                                   sum(ib.price_net) as price_net
                                                   from Invoice_Head ih
                                                   join Invoice_Body ib on ib.trx_no = ih.trx_no and ib.void = false
                                                   where ih.status = 'C'
                                                   GROUP by date(ih.created_date),ih.trx_no ,ib.item_code ) p
                                                   join(
                                                   SELECT date(t.created_date) as date,t.trans_desc ,t.item_code ,sum(abs(t.small_qty) * t.small_cost) as cost
                                                   from Transactions t 
                                                   where t.trans_desc <> '' and t.small_qty < 0 
                                                   group by date(t.created_date),t.trans_desc ,t.item_code ) c 
                                                   on c.date = p.date 
                                                   and c.trans_desc = p.trx_no
                                                   and c.item_code = p.item_code
                                                   join Item i on i.code = c.item_code
                                                   where p.price_net > 0 ";
                            if (set_code != "")
                            {
                                cmd_sqlite.CommandText += "and i.code = '" + set_code + "' ";
                            }


                            cmd_sqlite.CommandText += @"and c.date between '" + currentDate_from.ToString("yyyy-MM-dd") + @"' and '" + currentDate_to.ToString("yyyy-MM-dd") + @"' 
                                                    group by i.code,i.name,i.small_unit order by profit " + sort + " ";

                          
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
                                    worksheet.Cells[i + 2, 1] = dt.Rows[i]["name"].ToString();
                                    worksheet.Cells[i + 2, 2] = dt.Rows[i]["qty"].ToString();
                                    worksheet.Cells[i + 2, 3] = dt.Rows[i]["unit"].ToString();
                                    worksheet.Cells[i + 2, 4] = dt.Rows[i]["price_sum"].ToString();
                                    worksheet.Cells[i + 2, 5] = dt.Rows[i]["discount"].ToString();
                                    worksheet.Cells[i + 2, 6] = dt.Rows[i]["price_net"].ToString();
                                    worksheet.Cells[i + 2, 7] = dt.Rows[i]["cost"].ToString();
                                    worksheet.Cells[i + 2, 8] = dt.Rows[i]["profit"].ToString();
                                  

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
                // MessageBox.Show(path_load, "ดาวน์โหลดไฟล์ เรียบร้อย", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
    }
}
