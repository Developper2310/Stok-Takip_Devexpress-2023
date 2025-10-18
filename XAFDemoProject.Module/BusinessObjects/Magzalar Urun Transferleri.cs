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
    public class Ana_Depo_Magaza_Transferleri : BaseObject
    { // Inherit from a different class to provide a custom primary key, concurrency and deletion behavior, etc. (https://documentation.devexpress.com/eXpressAppFramework/CustomDocument113146.aspx).
        // Use CodeRush to create XPO classes and properties with a few keystrokes.
        // https://docs.devexpress.com/CodeRushForRoslyn/118557
        public Ana_Depo_Magaza_Transferleri(Session session)
            : base(session)
        {
        }
        public override void AfterConstruction()
        {
            base.AfterConstruction();
            s = true;
            {
                
            }
            // Place your initialization code here (https://documentation.devexpress.com/eXpressAppFramework/CustomDocument112834.aspx).
        }


        AnaDepo anadepoKaydi2;
        MagazaUrunleri magazaUrunKaydi;
        Magazalar magaza;
        Urunler urun;
        bool s;
        DateTime tarih;
        int adet;
        string aciklama;
        public TransferT TransferTuru;


        public enum TransferT
        {
            Mal_Gonderme,
            Mal_Alımı
        }


        [Size(SizeAttribute.DefaultStringMappingFieldSize)]
        public string Aciklama
        {
            get => aciklama;
            set => SetPropertyValue(nameof(Aciklama), ref aciklama, value);
        }


        public int Adet
        {
            get => adet;
            set => SetPropertyValue(nameof(Adet), ref adet, value);
        }


        public DateTime Tarih
        {
            get => tarih;
            set => SetPropertyValue(nameof(Tarih), ref tarih, value);
        }

        public Urunler Urun
        {
            get => urun;
            set => SetPropertyValue(nameof(Urun), ref urun, value);
        }

        
        public AnaDepo AnadepoKaydi2
        {
            get => anadepoKaydi2;
            set => SetPropertyValue(nameof(AnadepoKaydi2), ref anadepoKaydi2, value);
        }
        public Magazalar Magaza
        {
            get => magaza;
            set => SetPropertyValue(nameof(Magaza), ref magaza, value);
        }
                
        public MagazaUrunleri MagazaUrunKaydi
        {
            get
            {
                return magazaUrunKaydi;
            }
            set
            {
                SetPropertyValue(nameof(MagazaUrunKaydi), ref magazaUrunKaydi, value);
            }
        }
        [Association("MUT-AA2")]
        public XPCollection<AnaArkaPlan2> Kayitlar => GetCollection<AnaArkaPlan2>(nameof(Kayitlar));



        protected override void OnSaving()
        {
            base.OnSaving();
            if (Session.IsNewObject(this))
            {
                if (Magaza == null)
                {
                    throw new UserFriendlyException("Mağazayi Seçin");
                }
                
                if (s)
                {
                    StokTakipMetodlari transfer = new StokTakipMetodlari(Session);
                    transfer.Transfer(this);
                    transfer.Transferler(this,anadepoKaydi2, magazaUrunKaydi);               
                    
                    s = false;
                }
            }
        }
    }
}