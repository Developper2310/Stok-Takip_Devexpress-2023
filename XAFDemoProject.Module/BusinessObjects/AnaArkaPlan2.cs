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
    public class AnaArkaPlan2 : BaseObject
    { // Inherit from a different class to provide a custom primary key, concurrency and deletion behavior, etc. (https://documentation.devexpress.com/eXpressAppFramework/CustomDocument113146.aspx).
        // Use CodeRush to create XPO classes and properties with a few keystrokes.
        // https://docs.devexpress.com/CodeRushForRoslyn/118557
        public AnaArkaPlan2(Session session)
            : base(session) 
        {
        }
        public override void AfterConstruction()
        {
            base.AfterConstruction();
            // Place your initialization code here (https://documentation.devexpress.com/eXpressAppFramework/CustomDocument112834.aspx).
        }


        Ana_Depo_Magaza_Transferleri transferIslemi;
        int adet;
        Urunler urun;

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


        [Association("MUT-AA2")]
        public Ana_Depo_Magaza_Transferleri TransferIslemi
        {
            get => transferIslemi;
            set => SetPropertyValue(nameof(TransferIslemi), ref transferIslemi, value);
        }

        protected override void OnSaving()
        {
            base.OnSaving();
            if (Urun == null)
            {
                throw new UserFriendlyException("Lütfen Ürün Seçiniz !");
            }
            if (adet<=0)
            {
                throw new UserFriendlyException("Lütfen geçerli bir Adet değeri giriniz !");
            }
        }

    }
}