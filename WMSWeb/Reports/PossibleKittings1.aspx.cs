//----------------------------------------------------------------------------------
// <Introduction>
//     This code was written by sudhakar (sudhakarreddy_padire@gmail.com). 
//     Created: Tuesday October 21, 2008  
//
//     Changes to this file may cause incorrect behavior.
//   
//     Revisions -----------------------------------------------------------------
//     Date          Name                Description
//     
//
// </Introduction>
//----------------------------------------------------------------------------------
using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using QI.BLL.WMS;
using QI;

namespace QI.UI.Admin
{
    public partial class Admin_kitting_possible_kitting : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           // lblMsg.Text = "";
            if (!Page.IsPostBack)
            {
                BOM.ListBOM _bomlist = new BOM.ListBOM();
                BOM.ListBOM boms = BOM.GetBOMs();

                Hashtable ht = new Hashtable();
                foreach (BOM bom in boms)
                {
                    //BOM.ListBOM _compolist = new BOM.ListBOM();
                    int minQty = int.MaxValue;
                    BOM.ListBOM components = BOM.GetBOMsAssemblyID(bom.ProductID);
                    if (components.Count > 0)
                    {                        
                        foreach (BOM compo in components)
                        {          
                            if (compo.Level == 1)
                            {
                                if (!ht.ContainsKey(compo.ProductID))
                                {                               
                                   ht.Add(compo.ProductID, ProductSuppliment.GetProductCurrentStock(compo.ProductID, this.CurrentWarehouseID, false));
                                }

                                if (Convert.ToInt32(ht[compo.ProductID]) >= compo.Qty)
                                {
                                    int tempQty = Convert.ToInt32(ht[compo.ProductID]) / compo.Qty;
                                    if (minQty > tempQty)
                                        minQty = tempQty;
                                   
                                    //compo.Path = String.Format("{0}", Convert.ToInt32(ht[compo.ProductID]) - (compo.Qty * tempQty));
                                   // compo.RootQty = ht[compo.ProductID];
                                    ht[compo.ProductID] = Convert.ToInt32(ht[compo.ProductID]) - (compo.Qty * tempQty);
                                }
                                else
                                {
                                    minQty = 0;
                                }
                            }

                            if (minQty == 0)
                                goto Forward;
                         
                        }

                    Forward:
                        {
                        }


                    }

                    if (minQty > 0)
                    {
                       // bom.ChildBOM = _compolist;
                        bom.RootQty = minQty;
                        _bomlist.Add(bom);
                    }                    
                }

                gvwBOM.DataSource = _bomlist;
                gvwBOM.DataBind();
            }
            base.Page_Load(sender, e);
        }

        protected void gvwBOM_DataBound(object sender, EventArgs e)
        {
            this.GridView_DataBound(sender, e);
        }

        protected void gvwBOM_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            this.GridView_RowCommand(sender, e);
        }

        protected void gvwBOM_RowCreated(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            this.GridView_RowCreated(sender, e);
        }

        public override void VerifyRenderingInServerForm(Control control)
        {
            //base.VerifyRenderingInServerForm(control);
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (gvwBOM.Rows.Count > 0)
            {

                GridViewExportUtil.Export("Possible Kittings", gvwBOM);
            }
        }
    }
}