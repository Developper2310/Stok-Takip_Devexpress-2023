using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Layout;
using DevExpress.ExpressApp.Model.NodeGenerators;
using DevExpress.ExpressApp.SystemModule;
using DevExpress.ExpressApp.Templates;
using DevExpress.ExpressApp.Utils;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using XAFDemoProject.Module.BusinessObjects;

namespace XAFDemoProject.Module.Controllers
{
    public class StokGirisCikisListController : ViewController<ListView>
    {
        public StokGirisCikisListController()
        {
            TargetObjectType = typeof(StokHareketleri);
        }

        protected override void OnActivated()
        {
            base.OnActivated();
            ListView currentListView = View as ListView;

            if (currentListView != null)
            {
                currentListView.CollectionSource.CriteriaApplied += CollectionSource_CriteriaApplied;
            }
        }

        protected override void OnDeactivated()
        {
            base.OnDeactivated();
            ListView currentListView = View as ListView;

            if (currentListView != null)
            {
                currentListView.CollectionSource.CriteriaApplied -= CollectionSource_CriteriaApplied;
            }
        }

        private void CollectionSource_CriteriaApplied(object sender, EventArgs e)
        {
            if (View.ObjectTypeInfo.Type == typeof(StokHareketleri))
            {
                // Stok giriş ve çıkışlarını listeye eklemek için kullanılan kriter
                CriteriaOperator criteria = CriteriaOperator.Parse("GirisCikis = ? OR GirisCikis = ?", true, false);
                View.CollectionSource.Criteria["StokGirisCikisFilter"] = criteria;
            }
        }
    }
}