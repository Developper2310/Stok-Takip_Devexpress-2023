using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;
using DevExpress.XtraSpreadsheet.Import.Xls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using static DevExpress.XtraPrinting.Native.ExportOptionsPropertiesNames;

namespace XAFDemoProject.Module.BusinessObjects
{
    [DefaultClassOptions]
    //[ImageName("BO_Contact")]
    //[DefaultProperty("DisplayMemberNameForLookupEditorsOfThisType")]
    //[DefaultListViewOptions(MasterDetailMode.ListViewOnly, false, NewItemRowPosition.None)]
    //[Persistent("DatabaseTableName")]
    // Specify more UI options using a declarative approach (https://documentation.devexpress.com/#eXpressAppFramework/CustomDocument112701).
    public class Urunler : BaseObject
    { // Inherit from a different class to provide a custom primary key, concurrency and deletion behavior, etc. (https://documentation.devexpress.com/eXpressAppFramework/CustomDocument113146.aspx).
        // Use CodeRush to create XPO classes and properties with a few keystrokes.
        // https://docs.devexpress.com/CodeRushForRoslyn/118557
        public Urunler(Session session)
            : base(session)
        {
        }
        public override void AfterConstruction()
        {
            base.AfterConstruction();
            // Place your initialization code here (https://documentation.devexpress.com/eXpressAppFramework/CustomDocument112834.aspx).
        }




        Kategoriler kategori;
        Markalar markası;
        private int no;
        private string bilgi;
        private double fiyat;
        private string name;




        public string Bilgi
        {
            get => bilgi;
            set => SetPropertyValue(nameof(Bilgi), ref bilgi, value);
        }

        [Size(SizeAttribute.DefaultStringMappingFieldSize)]
        public string Name
        {
            get => name;
            set => SetPropertyValue(nameof(Name), ref name, value);
        }


        public double Fiyat
        {
            get => fiyat;
            set => SetPropertyValue(nameof(Fiyat), ref fiyat, value);
        }



        public int No
        {
            get => no;
            set => SetPropertyValue(nameof(No), ref no, value);
        }


        public Kategoriler Kategori
        {
            get => kategori;
            set => SetPropertyValue(nameof(Kategori), ref kategori, value);
        }

        public Markalar Markası
        {
            get => markası;
            set => SetPropertyValue(nameof(Markası), ref markası, value);
        }


        [Association("Urunler-Magazalar")]
        public XPCollection<Magazalar> Magazalar => GetCollection<Magazalar>(nameof(Magazalar));


        [Association("MagazaUrunleri-Urun")]
        public XPCollection<MagazaUrunleri> Magazalari
        {
            get
            {
                return GetCollection<MagazaUrunleri>(nameof(Magazalari));
            }
        }

        protected override void OnSaving()
        {
            base.OnSaving();

            if (Session.IsNewObject(this))
            {
                int? maxNo = (int?)Session.Evaluate<Urunler>(CriteriaOperator.Parse("Max(No)"), CriteriaOperator.Parse("1=1"));
                No = maxNo.HasValue ? maxNo.Value + 1 : 1;
            }
            if (Kategori == null || name == null || markası == null)
            {
                throw new UserFriendlyException("Lütfen tüm bilgileri doldurunuz");
            }

            if(fiyat <= 0)
            {
                throw new UserFriendlyException("Geçerli bir fiyat giriniz");
            }
        }   


    }
}