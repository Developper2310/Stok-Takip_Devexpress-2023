using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;
using DevExpress.XtraRichEdit.Model;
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
    public class AnaArkaPlan : BaseObject
    { // Inherit from a different class to provide a custom primary key, concurrency and deletion behavior, etc. (https://documentation.devexpress.com/eXpressAppFramework/CustomDocument113146.aspx).
        // Use CodeRush to create XPO classes and properties with a few keystrokes.
        // https://docs.devexpress.com/CodeRushForRoslyn/118557
        public AnaArkaPlan(Session session)
            : base(session)
        {
        }
        public override void AfterConstruction()
        {
            base.AfterConstruction();
            // Place your initialization code here (https://documentation.devexpress.com/eXpressAppFramework/CustomDocument112834.aspx).
        }


        AnaDepo kayitliUrunler;
        Urunler urun;
        AnaDepoStokHareketleri islem;
        int adet;


        
        public AnaDepo KayitliUrunler
        {
            get => kayitliUrunler;
            set => SetPropertyValue(nameof(KayitliUrunler), ref kayitliUrunler, value);
        }

        [Association("AA-ADSH")]
        public AnaDepoStokHareketleri Islem
        {
            get => islem;
            set => SetPropertyValue(nameof(Islem), ref islem, value);
        }

        
        public Urunler Urun
        {
            get => urun;
            set => SetPropertyValue(nameof(Urun), ref urun, value);
        }

        public int Adet
        {
            get => adet;
            set => SetPropertyValue(nameof(Adet), ref adet, value);
        }

        //      tedarikçi ileride buraya taşınacak mı karar vericem           ---------------------------------taşınmayacak:)

        protected override void OnSaving()
        {
            base.OnSaving();

            if (KayitliUrunler == null)
            {
                throw new UserFriendlyException("İşlem yapılacak Ürün Kaydını Seçin");                    
            }
            if(adet <= 0)
            {
                throw new UserFriendlyException("Geçerli bir adet değeri giriniz ( adet > 0 olmalı)");
            }
            Urun = KayitliUrunler.Urun;
        }
    }
}