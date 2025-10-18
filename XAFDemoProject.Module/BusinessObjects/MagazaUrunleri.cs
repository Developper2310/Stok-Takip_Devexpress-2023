using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace XAFDemoProject.Module.BusinessObjects
{
    [DefaultClassOptions]
    //[ImageName("BO_Contact")]
    //[DefaultProperty("DisplayMemberNameForLookupEditorsOfThisType")]
    //[DefaultListViewOptions(MasterDetailMode.ListViewOnly, false, NewItemRowPosition.None)]
    //[Persistent("DatabaseTableName")]
    // Specify more UI options using a declarative approach (https://documentation.devexpress.com/#eXpressAppFramework/CustomDocument112701).
    public class MagazaUrunleri : BaseObject
    { // Inherit from a different class to provide a custom primary key, concurrency and deletion behavior, etc. (https://documentation.devexpress.com/eXpressAppFramework/CustomDocument113146.aspx).
        // Use CodeRush to create XPO classes and properties with a few keystrokes.
        // https://docs.devexpress.com/CodeRushForRoslyn/118557
        public MagazaUrunleri(Session session)
            : base(session)
        {
        }
        public override void AfterConstruction()
        {
            k = true;
            base.AfterConstruction();
            // Place your initialization code here (https://documentation.devexpress.com/eXpressAppFramework/CustomDocument112834.aspx).
        }

        Ana_Depo_Magaza_Transferleri transferKaydi;
        private Magazalar magaza;
        private Urunler urun;
        private int stok;
        bool k;
        [Persistent(nameof(magaza) + "_" + nameof(Urun))] // Benzersizlik kuralı için özel alan adı
        [RuleUniqueValue("UniqueMagazaUrun", DefaultContexts.Save)]
        public string MagazaUrunKey => $"{magaza?.Oid}_{Urun?.Oid}";

        [Association("MagazaUrunleri-Magaza")]
        public Magazalar Magaza
        {
            get
            {
                return magaza;
            }
            set
            {
                SetPropertyValue(nameof(Magaza), ref magaza, value);
            }
        }

        [Association("MagazaUrunleri-Urun")]
        public Urunler Urun
        {
            get
            {
                return urun;
            }
            set
            {
                SetPropertyValue(nameof(Urun), ref urun, value);
            }
        }



        public int Stok
        {
            get
            {
                return stok;
            }
            set
            {
                SetPropertyValue(nameof(Stok), ref stok, value);
            }
        }


        protected override void OnSaving()
        {
            base.OnSaving();
            if(k) { 
            if(Session.IsNewObject(this))
            {

            
  
            }
            }
        }


    }
}