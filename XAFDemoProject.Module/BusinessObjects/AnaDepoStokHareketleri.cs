using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;
using Microsoft.CodeAnalysis.Differencing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;
using DevExpress.ExpressApp.Security;
using DevExpress.DashboardCommon;

namespace XAFDemoProject.Module.BusinessObjects
{
    [DefaultClassOptions]
    //[ImageName("BO_Contact")]
    //[DefaultProperty("DisplayMemberNameForLookupEditorsOfThisType")]
    //[DefaultListViewOptions(MasterDetailMode.ListViewOnly, false, NewItemRowPosition.None)]
    //[Persistent("DatabaseTableName")]
    // Specify more UI options using a declarative approach (https://documentation.devexpress.com/#eXpressAppFramework/CustomDocument112701).
    public class AnaDepoStokHareketleri : BaseObject
    { // Inherit from a different class to provide a custom primary key, concurrency and deletion behavior, etc. (https://documentation.devexpress.com/eXpressAppFramework/CustomDocument113146.aspx).
        // Use CodeRush to create XPO classes and properties with a few keystrokes.
        // https://docs.devexpress.com/CodeRushForRoslyn/118557
        public AnaDepoStokHareketleri(Session session)
            : base(session)
        {
        }
        public override void AfterConstruction()
        {
            a = true;
         
            base.AfterConstruction();
            // Place your initialization code here (https://documentation.devexpress.com/eXpressAppFramework/CustomDocument112834.aspx).
        }
        int adet;
        ApplicationUser currentUser;
        ApplicationUser düzenleyen;
        string acıklama;
        Urunler urun;
        Tedarikçiler tedarikci;
        public GirisCikis Giriscikisyap;

        private DateTime tarih;

        bool a;
        public DateTime Tarih
        {
            get => tarih;
            set => SetPropertyValue(nameof(Tarih), ref tarih, value);
        }

        public enum GirisCikis
        {
            Giris,
            Cikis
        }

        public ApplicationUser Düzenleyen
        {
            get => düzenleyen;
            set => SetPropertyValue(nameof(Düzenleyen), ref düzenleyen, value);
        }



        public Tedarikçiler Tedarikci
        {
            get => tedarikci;
            set => SetPropertyValue(nameof(Tedarikci), ref tedarikci, value);
        }

        
        public int Adet
        {
            get => adet;
            set => SetPropertyValue(nameof(Adet), ref adet, value);
        }

        public Urunler Urun
        {
            get => urun;
            set => SetPropertyValue(nameof(Urun), ref urun, value);
        }

         

        [Size(SizeAttribute.DefaultStringMappingFieldSize)]
        public string Acıklama
        {
            get => acıklama;
            set => SetPropertyValue(nameof(Acıklama), ref acıklama, value);
        }


        [Association("AA-ADSH")]
        public XPCollection<AnaArkaPlan> AnadepoStoklarıListesi => GetCollection<AnaArkaPlan>(nameof(AnadepoStoklarıListesi));


        protected override void OnSaving()
        {
            base.OnSaving();

            if (Session.IsNewObject(this))
            {
                if (AnadepoStoklarıListesi == null)
                {
                throw new UserFriendlyException("İşlem yapılacak Stok Kaydını seçin");
                }
                
                if (tedarikci==null && Giriscikisyap == GirisCikis.Giris)
                {
                    throw new UserFriendlyException("Urun Girişi Yapıldığında Tedarikçi belirtilmek zorundadır !");
                }
                if (tedarikci.Name=="YOK" && GirisCikis.Giris== Giriscikisyap)
                {
                    throw new UserFriendlyException("Ürün girişlerinde Tedarikci belirtilmelidir !");
                }


                if (a)
                {
                    StokTakipMetodlari anaharaket = new StokTakipMetodlari(Session);
                  
                    anaharaket.AnaHaraket(this);
                    currentUser = Session.FindObject<ApplicationUser>(CriteriaOperator.Parse("Oid=CurrentUserId()"));
                    düzenleyen = currentUser;
                    foreach (AnaArkaPlan item in AnadepoStoklarıListesi)
                    {
                        anaharaket.AnaDepoStokDegisim(this, item.KayitliUrunler);
                    }

                    a = false;
                }                     //Tek tek ekleme işlemleri
            
            }
        }
    }
}