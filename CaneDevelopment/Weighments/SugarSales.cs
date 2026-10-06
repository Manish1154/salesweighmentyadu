using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public partial class SugarSales : SForm
    {

        
        SugarSale_BL SUG = new SugarSale_BL();       
        decimal sugaramt = 0, Old = 0, _dec = 0, _oldamt, _purbal = 0;
        public SugarSales()
        {
            InitializeComponent();
        }
        DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
        private void SugarSales_Load(object sender, EventArgs e)
        {
            label20.Text = Constr.currentuser;// MyConnection.UserCode;
            DataRow DR = SUG.getSugarrate();
            if (DR != null)
            {
                TokenDt.Value = Convert.ToDateTime(DR["dt"].ToString());
                txtrate.Text = DR["srate"].ToString();
            }
            else
            {
                MessageBox.Show("Today Rate not Defind:");
                this.Close();
            }
            san_form1.start();
        }
        string fromdt = "";
        string Todate = "";

        private void txtvill_Leave(object sender, EventArgs e)
        {

            if (txtvill.Text.Trim().Length > 0)
            {
                DataRow dr = SUG.GetVillage(txtvill.Text.Trim());
                if (dr != null)
                {
                    txtvillname.Text = dr["v_name"].ToString();
                }
                else
                {
                    Clean();
                }

            }
        }

        private void txtgrower_Leave(object sender, EventArgs e)
        {
            if (txtvill.Text.Trim().Length > 0 && txtgrower.Text.Trim().Length > 0)
            {
                DataRow dr = SUG.getGrowerDetails(txtvill.Text.Trim(), txtgrower.Text.Trim());
                TempRecvr = 0;
                if (dr != null)
                {
                    int glock = 0, gpaylock = 0, nonacc = 0;
                    int.TryParse(dr["g_lock"].ToString(), out glock);
                    int.TryParse(dr["g_pay_lock"].ToString(), out gpaylock);
                    int.TryParse(dr["bankcd"].ToString(), out nonacc);
                    Dtfrom.Value = Convert.ToDateTime(dr["Datefrom"]);
                    dtTo.Value = Convert.ToDateTime(dr["Dateto"]);

                    if (glock == 0)
                    {
                        if (gpaylock == 0)
                        {
                            if (nonacc != 0)
                            {
                                txtSociety.Text = dr["So_name"].ToString();
                                txtgname.Text = dr["g_name"].ToString();
                                txtfather.Text = dr["g_father"].ToString();
                                txtbnkcd.Text = dr["g_bankcd"].ToString();
                                txtbankacc.Text = dr["g_bankac"].ToString();
                                txtbank.Text = dr["Bnkname"].ToString();
                                txtaadhar.Text = dr["g_aadhar_no"].ToString();
                                txtmobile.Text = dr["g_mob_number"].ToString();
                                txtifsc.Text = dr["Ifsccode"].ToString();
                                BindGrid();
                                txtqty.Text = "";
                                txtqty.Focus();

                            }
                            else
                            {
                                MessageBox.Show("Non Account Holder Not Entitle For Sugar!");
                                txtgrower.Text = "";
                                txtgrower.Focus();

                            }

                        }
                        else
                        {
                            MessageBox.Show("Grower Payment Is Lock");
                            txtgrower.Text = "";
                            txtgrower.Focus();

                        }

                    }
                    else
                    {
                        MessageBox.Show("Grower Is Lock");
                        txtgrower.Text = "";
                        txtgrower.Focus();

                    }
                }
                else
                {
                    MessageBox.Show("Invalid Grower Code");
                    txtgrower.Text = "";
                    txtgrower.Focus();
                }

            }
            else
            {
                Clean();
            }

        }
        decimal Amount = 0;
        DataTable dt = new DataTable();
        string code = "";
        private void BindGrid()
        {
            dataGridView1.Rows.Clear();
            //dt = new DataTable();
            DataRow dr = SUG.GrowerSummary(txtvill.Text.Trim(), txtgrower.Text.Trim());
            if (dr != null)
            {
                txtunpaidpur.Text = dr["Pur"].ToString();
                txtbalqty.Text = Convert.ToDecimal(dr["Net"]).ToString("0.00");
                txtdueamt.Text = Convert.ToDecimal(dr["Balance"]).ToString("0.00");
                txtbal.Text = Convert.ToDecimal(dr["Amount"]).ToString("0.00");
                CalulateAdvance(txtvill.Text.Trim(), txtgrower.Text.Trim());

            }

            DataTable dt = SUG.GetGridDataview(txtvill.Text.Trim(), txtgrower.Text.Trim());
            int srno = 1; /// it use by grid -1 sr number..
            DataRow dr1 = SUG.GetFreezDate();
            for (int a = 0; a < dt.Rows.Count; a++)
            {
                if (dt.Rows[a]["m_Centre"].ToString() != dr1["Gatecode"].ToString())
                {
                    if (Convert.ToDateTime(dt.Rows[a]["m_date"].ToString()) >= Convert.ToDateTime(dr1["FreezDate"].ToString())) ///Condision Date Check Less Then Freez date.///
                    {
                        continue;
                    }
                }
                dataGridView1.Rows.Add(1);
                dataGridView1[0, srno - 1].Value = srno; //dt.Rows[a]["Srno"].ToString();
                dataGridView1[1, srno - 1].Value = dt.Rows[a]["m_number"].ToString();
                dataGridView1[2, srno - 1].Value = dt.Rows[a]["m_date"].ToString();
                dataGridView1[3, srno - 1].Value = Convert.ToDecimal(dt.Rows[a]["m_amount"]).ToString("0.00");
                dataGridView1[4, srno - 1].Value = Convert.ToDecimal(dt.Rows[a]["m_adv_amt"]).ToString("0.00");
                dataGridView1[5, srno - 1].Value = Convert.ToDecimal(dt.Rows[a]["Bal"]).ToString("0.00");
                dataGridView1[6, srno - 1].Value = "0.00";
                Amount += Convert.ToDecimal(dt.Rows[a]["m_amount"].ToString());
                code = dt.Rows[a]["Srno"].ToString();
                srno++;

            }


        }

        private void CalulateAdvance(string vcode, string gcode)      ///// Loan Details in text box////  view Not exists in Vibrant --- (Loan,Loan_type,Payments,advpay_dtl)
        {
            decimal rate, _total = 0, _Grossamt, Total = 0, floan = 0, sloan = 0, advance = 0, posting = 0;
            DataRow Advance = SUG.GetAdvanceloand(vcode, gcode);   //mill pur Advance Loan
            txtadvance.Text = Convert.ToDecimal(Advance["Purchy_adv"]).ToString("0.00");

            DataRow factloan = SUG.GetFactLoan(vcode, gcode);  ///Advance Factory Loan
            txtfloan.Text = Convert.ToDecimal(factloan["Loan_amt"]).ToString("0.00");

            DataRow Socloan = SUG.GetSocietyloan(vcode, gcode); ///Society Loan
            txtsloan.Text = Convert.ToDecimal(Socloan["Loan_amt"]).ToString("0.00");

            DataRow Inqueloan = SUG.GetInqueloan(vcode, gcode);  /// Inque loan
            txtposting.Text = Convert.ToDecimal(Inqueloan["Adv_paid_already"]).ToString("0.00");

            decimal.TryParse(txtbal.Text.Trim(), out _Grossamt);
            decimal.TryParse(txtadvance.Text.Trim(), out advance);
            decimal.TryParse(txtfloan.Text.Trim(), out floan);
            decimal.TryParse(txtsloan.Text.Trim(), out sloan);
            decimal.TryParse(txtposting.Text.Trim(), out posting);
            decimal.TryParse(txtrate.Text.Trim(), out rate);
            Total = floan + sloan + advance + posting;
            txtloan.Text = Total.ToString();
            _total = _Grossamt - Total;
            txtdueamt.Text = _total.ToString();
            if (rate == 0)
            {
                txtbag.Text = "0";
            }
            else
            {
                decimal Max = Math.Floor(_total / rate);
                txtbag.Text = Max.ToString();
            }


        }


        private void txtexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtqty_KeyPress(object sender, KeyPressEventArgs e)
        {


        }

        private void txtqty_TextChanged(object sender, EventArgs e)
        {
            if (txtrate.Text.Length > 0 && txtrate.Text != null)
            {
                decimal Total = 0, Rate = 0, QTY = 0;
                decimal.TryParse(txtrate.Text, out Rate);
                decimal.TryParse(txtqty.Text, out QTY);
                Total = QTY * Rate;
                txtamt.Text = Total.ToString();
                decimal.TryParse(txtamt.Text, out sugaramt);
                BindGrid();

            }
            else
            {
                MessageBox.Show("Today Rate Not Defied :");
                txtqty.Focus();
                txtqty.Text = "";
            }


        }

        private void dataGridView1_txtselectd_Click(object sender, EventArgs e)
        {

        }

        private void txtqty_Leave(object sender, EventArgs e)
        {
            if (txtqty.Text.Length > 0 && txtrate.Text != null)
            {
                txtRecover.Text = "0.00";
                decimal _bag = 0, _qty = 0;
                decimal.TryParse(txtbag.Text.Trim(), out _bag);
                decimal.TryParse(txtqty.Text.Trim(), out _qty);
                if (_bag >= _qty)
                {

                    decimal Total, Loan;
                    decimal.TryParse(txtamt.Text, out Total);
                    decimal.TryParse(txtloan.Text, out Loan);
                    decimal Rem = Amount - (Loan + Total);
                    if (Rem < 0)
                    {
                        MessageBox.Show("Balance Amount IsNot Exists :");
                        txtqty.Text = "";
                        txtqty.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Qty Not Valid :");
                    txtqty.Text = "";
                    txtqty.Focus();

                }
            }
            else
            {
                //MessageBox.Show("Qty Can Not Blank :");
                txtqty.Focus();
                txtqty.Text = "";
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
            Clean();
        }

        private void Clean()
        {
            TempRecvr = 0;
            txtdueamt.Text = "0.00";
            txtgname.Text = "";
            txtfather.Text = "";
            txtbnkcd.Text = "";
            txtbankacc.Text = "";
            txtbank.Text = "";
            txtaadhar.Text = "0";
            txtmobile.Text = "0";
            txtqty.Text = "";
            txtamt.Text = "0.00";
            txtadvance.Text = "0.00";
            //txtrate.Text = "0";
            txtloan.Text = "0.00";
            txtgrower.Text = "";
            txtvillname.Text = "";
            txtvill.Text = "";
            txtbag.Text = "0";
            txtbal.Text = "0.00";
            txtbalqty.Text = "0.00";
            txtunpaidpur.Text = "0";
            txtifsc.Text = "";
            txtfloan.Text = "0.00";
            txtsloan.Text = "0.00";
            txtposting.Text = "0.00";
            //txtrate.Text = "";
            txtSociety.Text = "";
            dataGridView1.Rows.Clear();
            txtRecover.Text = "0.00";
            txtvill.Focus();

        }

        private void btnsave_Click(object sender, EventArgs e)
        {

            try
            {
                string _token = SUG.getNextToken();
                if (sugaramt == 0)
                {

                    string Query = " ";
                    int Purcount = 0;
                    foreach (DataGridViewRow item in dataGridView1.Rows)
                    {
                        decimal sugarded_purchywise = 0;
                        var newded = dataGridView1.Rows[item.Index].Cells[6].Value.ToString();
                        decimal.TryParse(newded, out sugarded_purchywise);
                        if (sugarded_purchywise > 0)
                        {
                            decimal _Advamt = 0, _wgt = 0;
                            DataRow PurDet = SUG.GetSinglePurchyDetails(dataGridView1.Rows[item.Index].Cells[1].Value.ToString());
                            decimal.TryParse(PurDet["Advamt"].ToString(), out _Advamt);
                            decimal.TryParse(PurDet["Netwt"].ToString(), out _wgt);
                            Query = Query + @"Insert into SUG_PUR(SM_TOKEN,SM_NUMBER,SM_DATE,SM_VILL,SM_GROW,SM_CATEG,SM_OPER,SM_ADV_DT,SM_ADV_TM,SM_AVL_AMT,SM_ADV_AMT,SM_SYS_DTTM,SM_COUNTER) Values";
                            Query = Query + "('" + _token.Trim().ToString() + "','" + dataGridView1.Rows[item.Index].Cells[1].Value.ToString() + "','" + dataGridView1.Rows[item.Index].Cells[2].Value.ToString() + "','" + txtvill.Text.Trim() + "','" + txtgrower.Text.Trim() + "','" + PurDet["Categ"].ToString() + "','" + Constr.currentuser + "','" + TokenDt.Value.ToString("dd-MMM-yyyy") + "',Format(getdate(),'HHmm'),'" + dataGridView1.Rows[item.Index].Cells[5].Value.ToString() + "','" + dataGridView1.Rows[item.Index].Cells[6].Value.ToString() + "',getdate(),1);";
                            Query = Query + "Update vib_Mill_pur set m_adv_amt = m_adv_amt +'" + dataGridView1.Rows[item.Index].Cells[6].Value.ToString() + "' where m_number ='" + dataGridView1.Rows[item.Index].Cells[1].Value.ToString() + "';";
                            Purcount++;
                        }
                    }
                    Query = Query + @"Insert into SUG_Bag(SUG_TOKEN,SUG_VILL,SUG_GROW,SUG_ADV_DT,SUG_ADV_TM,SUG_OPER,SUG_NOPUR,SUG_RATE,SUG_QTY,SUG_NOBAG,SUG_AVL_AMT,SUG_ADV_AMT,SUG_COUNTER) Values";
                    Query = Query + "('" + _token.Trim().ToString() + "','" + txtvill.Text.Trim() + "','" + txtgrower.Text.Trim() + "','" + TokenDt.Value.ToString("dd-MMM-yyyy") + "',Format(getdate(),'HHmm'),'" + Constr.currentuser + "','" + Purcount + "','" + txtrate.Text.Trim() + "','" + txtqty.Text.Trim() + "','" + Convert.ToInt32(txtqty.Text.Trim()) * 2 + "','" + txtdueamt.Text.ToString() + "','" + txtRecover.Text.ToString() + "',1);";
                    int Res = SUG.SaveData("begin" + Query + "end;");
                    if (Res > 0)
                    {
                        MessageBox.Show("Save Token No- '" + _token.Trim().ToString() + "'");
                        //PrintOUT(_token.ToString().Trim());
                        Clean();
                        dataGridView1.Rows.Clear();
                        txtvill.Focus();
                    }
                    else
                    {
                        MessageBox.Show("Error");
                    }
                }
                else
                {
                    MessageBox.Show("Please Deducation Value Check :");
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);

            }


        }

        //private void PrintOUT(string srno)
        //{
        //    DataSet Dset = null;
        //    try
        //    {
        //        Cursor.Current = Cursors.WaitCursor;
        //        DataTable dt = SW.getPrinSlip(srno);
        //        if (dt.Rows.Count > 0)
        //        {
        //            StringBuilder strb = new StringBuilder();
        //            //string Header = season.GetUnitName();
        //            //string Header1 = Header.Substring(0, 25);
        //            //string Header2 = Header.Substring(27);
        //            //strb.Append("                " + Convert.ToChar(14).ToString() + "" + Header1.PadRight(34) + "");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            //strb.Append("    " + Convert.ToChar(14).ToString() + "" + Header2.PadRight(34) + "");
        //            strb.Append("              BHSL UNIT -BILAI CS 2021-22      ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("        *** FARMER SUGAR DISTRIBUTION  SLIP ***           ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.AppendLine("=========================================================================================");
        //            strb.AppendLine("  Invoice No.  :" + " " + dt.Rows[0]["Sug_token"].ToString().PadRight(12) + "             	     Date & Time      : ");
        //            strb.AppendLine("V-Code & Name  : " + "" + dt.Rows[0]["G_vill"].ToString().PadRight(2) + " - " + dt.Rows[0]["V_name"].ToString().PadRight(12) + "     	     Sugar Bags(Nos.) : " + dt.Rows[0]["Sug_NoBag"].ToString());
        //            strb.AppendLine("G-Code & Name  : " + "" + dt.Rows[0]["G_Code"].ToString().PadRight(2) + " - " + dt.Rows[0]["G_name"].ToString().PadRight(12) + "  	             Sugar Qty (Qtls) : " + dt.Rows[0]["Sug_Qty"].ToString());
        //            strb.AppendLine("  Father Name  : " + "" + dt.Rows[0]["G_father"].ToString().PadRight(12) + "     		     Sugar Rate       : " + Convert.ToDecimal(dt.Rows[0]["Sug_Rate"]).ToString("0.00"));
        //            strb.AppendLine("     BNK NAME  : " + "" + dt.Rows[0]["BNKNAME"].ToString().PadRight(12) + " 	                     Advance/Loan     : " + Convert.ToDecimal(dt.Rows[0]["Sug_Adv_amt"]).ToString("0.00"));
        //            strb.AppendLine("    Ifsc Code  : " + "" + dt.Rows[0]["Bnk_Ifsc"].ToString().PadRight(12) + "                        Account No.      : " + dt.Rows[0]["G_bankac"].ToString().PadRight(12) + " ");
        //            strb.AppendLine("------------------------------------------------------------------------------------------");
        //            strb.Append(" Purchy Date    Purchy Number        IndentNo         Category     Advance/Loan  ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("------------------------------------------------------------------------------------------");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            decimal Totalamt = 0, amount = 0;
        //            for (int a = 0; a < dt.Rows.Count; a++)
        //            {
        //                strb.Append(" " + dt.Rows[a]["Su_date"].ToString().PadRight(8) + "     " + dt.Rows[a]["Su_number"].ToString().PadRight(5) + "              " + dt.Rows[a]["m_indent"].ToString() + "     " + dt.Rows[0]["Sug_rate"].ToString().PadRight(2) + "          " + Convert.ToDecimal(dt.Rows[a]["Su_amount"]).ToString("0.00") + " ");
        //                strb.Append(SugarCane.print.printtolpt.crlf);
        //                decimal.TryParse("  " + dt.Rows[a]["Su_Amount"].ToString(), out amount);
        //                Totalamt = Totalamt + amount;
        //                //dt.Rows[0]["BNKNAME"].ToString() = "";
        //            }
        //            strb.Append("------------------------------------------------------------------------------------------");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                    Total Amount :  " + Totalamt.ToString("0.00") + "     ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("------------------------------------------------------------------------------------------");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append(" In Words :-");
        //            Totalamt = 0;
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("      Signature of                Signature of                 Signature of    ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("       A/C Person                  Cane Dprt                      Farmer     ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("=========================================================================================");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                          To be filled by Gatekeeper                           ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            strb.Append(SugarCane.print.printtolpt.crlf);
        //            strb.Append("                                                                               ");
        //            string FileName = "Sugar.txt";
        //            StreamWriter wrt = new StreamWriter(FileName);
        //            wrt.Write(strb.ToString());
        //            wrt.Close();
        //            strb.Append(SugarCane.print.printtolpt.crlf);

        //            //SugarCane.print.printtolpt.Print(strb.ToString());
        //            Cursor.Current = Cursors.Default;
        //        }
        //        else
        //        {
        //            //MessageBox.Show("Data Not Found");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //    finally
        //    {
        //        if (Dset != null) Dset = null;
        //        Cursor.Current = Cursors.Default;
        //    }

        //}


        string Rowindex = "0";
        string Colindex = "0";
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Rowindex = e.RowIndex.ToString();
            Colindex = e.ColumnIndex.ToString();
            ClickResult(Rowindex, Colindex);

        }
        decimal TempRecvr = 0;
        private void ClickResult(string Rowindex, string Colindex)
        {
            int ColumnIndex = 0;
            int.TryParse(Colindex, out ColumnIndex);
            int _RowIndex = 0;
            int.TryParse(Rowindex, out _RowIndex);
            if (ColumnIndex == 7 && _RowIndex >= 0)
                this.dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);

            if (code != "")
            {

                if (txtqty.Text.Length > 0 && txtqty.Text != null)
                {
                    if ((bool)this.dataGridView1.CurrentCell.Value == true)
                    {
                        if (sugaramt <= 0)
                        {
                            this.dataGridView1.CurrentCell.Value = false;
                            btnsave.Focus();
                            return;

                        }
                        var newded = dataGridView1.Rows[_RowIndex].Cells[3].Value.ToString();
                        decimal.TryParse(newded, out _oldamt);
                        var ded = dataGridView1.Rows[_RowIndex].Cells[4].Value.ToString();
                        decimal.TryParse(ded, out _dec);
                        _purbal = _oldamt - _dec;
                        if (_purbal != 0)
                        {

                            if (sugaramt > _purbal)
                            {
                                dataGridView1.Rows[_RowIndex].Cells[6].Value = _purbal.ToString("0.00");// _oldamt - _dec;
                                sugaramt = sugaramt - _purbal;
                                TempRecvr = TempRecvr + _purbal;
                                txtRecover.Text = TempRecvr.ToString("0.00");

                            }
                            else
                            {
                                if (sugaramt != 0)
                                {
                                    dataGridView1.Rows[_RowIndex].Cells[6].Value = sugaramt.ToString("0.00"); //+ _dec;
                                    TempRecvr = TempRecvr + sugaramt;
                                    txtRecover.Text = TempRecvr.ToString("0.00");
                                    sugaramt = 0;

                                }

                            }

                        }

                    }
                    else
                    {
                        decimal _retrurnamt = 0, _Advamt = 0;
                        decimal.TryParse(dataGridView1.Rows[_RowIndex].Cells[6].Value.ToString(), out _retrurnamt);
                        dataGridView1.Rows[_RowIndex].Cells[6].Value = "0.00";// Advamt;
                        sugaramt = sugaramt + (_retrurnamt - _Advamt);
                        TempRecvr = TempRecvr - _retrurnamt;
                        txtRecover.Text = TempRecvr.ToString("0.00");

                    }
                }
                else
                {
                    MessageBox.Show("Please Put Qty... :");
                    txtqty.Focus();

                }

            }
            else
            {

                MessageBox.Show("Please Put Villag & Grower Code :");
                txtvill.Focus();
            }


        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            decimal Total = 0, Rate = 0, QTY = 0;
            decimal.TryParse(txtrate.Text, out Rate);
            decimal.TryParse(txtqty.Text, out QTY);
            Total = QTY * Rate;
            txtamt.Text = Total.ToString();
            decimal.TryParse(txtamt.Text, out sugaramt);
            txtRecover.Text = "0.00";
            txtmillpur.Text = "";
            TempRecvr = 0;
            BindGrid();

        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString(Data, new Font("Arial", 11, FontStyle.Regular), Brushes.Black, 0, 0);
            int count = 0;
            count++;
        }
        string Data = "";

        private void txtmillpur_TextChanged(object sender, EventArgs e)
        {
            txtRecover.Text = "0.00";
            TempRecvr = 0;
            FiltterBindData();

        }

        private void FiltterBindData()
        {
            if (txtvill.Text.Trim().Length > 0 && txtgrower.Text.Trim().Length > 0)
            {

                dataGridView1.Rows.Clear();
                //dt = new DataTable();
                DataRow dr = SUG.GrowerSummary(txtvill.Text.Trim(), txtgrower.Text.Trim());
                if (dr != null)
                {
                    txtunpaidpur.Text = dr["Pur"].ToString();
                    txtbalqty.Text = Convert.ToDecimal(dr["Net"]).ToString("0.00");
                    txtdueamt.Text = Convert.ToDecimal(dr["Balance"]).ToString("0.00");
                    txtbal.Text = Convert.ToDecimal(dr["Amount"]).ToString("0.00");
                    CalulateAdvance(txtvill.Text.Trim(), txtgrower.Text.Trim());

                }
                DataTable dt = SUG.GetGridDataviewFillter(txtvill.Text.Trim(), txtgrower.Text.Trim(), txtmillpur.Text.Trim());
                int srno = 1;
                DataRow dr1 = SUG.GetFreezDate();
                for (int a = 0; a < dt.Rows.Count; a++)
                {
                    dataGridView1.Rows.Add(1);
                    if (dt.Rows[a]["m_Centre"].ToString() != dr1["Gatecode"].ToString())
                    {
                        if (Convert.ToDateTime(dt.Rows[a]["m_date"].ToString()) >= Convert.ToDateTime(dr1["FreezDate"].ToString()))
                        {
                            continue;
                        }
                    }
                    dataGridView1[0, srno - 1].Value = srno; //dt.Rows[a]["Srno"].ToString();
                    dataGridView1[1, srno - 1].Value = dt.Rows[a]["m_number"].ToString();
                    dataGridView1[2, srno - 1].Value = dt.Rows[a]["m_date"].ToString();
                    dataGridView1[3, srno - 1].Value = Convert.ToDecimal(dt.Rows[a]["m_amount"]).ToString("0.00");
                    dataGridView1[4, srno - 1].Value = Convert.ToDecimal(dt.Rows[a]["m_adv_amt"]).ToString("0.00");
                    dataGridView1[5, srno - 1].Value = Convert.ToDecimal(dt.Rows[a]["Bal"]).ToString("0.00");
                    dataGridView1[6, srno - 1].Value = "0.00";
                    Amount += Convert.ToDecimal(dt.Rows[a]["m_amount"].ToString());
                    code = dt.Rows[a]["Srno"].ToString();
                    srno++;
                }
            }

        }


    }
}
