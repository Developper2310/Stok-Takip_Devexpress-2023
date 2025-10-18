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
using DevExpress.XtraEditors;
using static System.Net.Mime.MediaTypeNames;
using System.ComponentModel;
using DevExpress.DashboardWeb.Native;

using DevExpress.ExpressApp.Security;

namespace XAFDemoProject.Module.BusinessObjects
{
    [DefaultClassOptions]
    [System.ComponentModel.DefaultProperty(nameof(Aciklama))]

    public class StokHareketleri : BaseObject
    {



        Magazalar magaza;
        Urunler urun;
        MagazaUrunleri urunKaydı;
        private bool a;
        string açıklama;
        private int adet;
        ApplicationUser currentUser;
        ApplicationUser editor;
        private DateTime tarih;
       


        public StokHareketleri(Session session)
     : base(session)
        {

        }
        public override void AfterConstruction()
        {
            base.OnSaving();
            tarih = DateTime.Now;
            currentUser = Session.FindObject<ApplicationUser>(CriteriaOperator.Parse("Oid=CurrentUserId()"));
            editor = currentUser;
            a = true;
            base.AfterConstruction();
        }




        public enum Islem
        {
            Iade,
            Satıs,
            File
        }

        private Islem girisCikis;




        [RuleRequiredField("RuleRequiredField for Position.Aciklama", DefaultContexts.Save, "A title must be specified")]
        public string Aciklama
        {
            get => açıklama;
            set => SetPropertyValue(nameof(Aciklama), ref açıklama, value);
        }


        public Islem GirisCikis
        {
            get => girisCikis;
            set => SetPropertyValue(nameof(GirisCikis), ref girisCikis, value);
        }


        public int Adet
        {
            get => adet;
            set => SetPropertyValue(nameof(Adet), ref adet, value);
        }

        [ModelDefault("PropertyEditorType", "DevExpress.ExpressApp.Web.Editors.ASPx.ASPxComboBoxPropertyEditor")]
        public ApplicationUser Editor
        {
            get => editor;
            set => SetPropertyValue(nameof(Editor), ref editor, value);
        }



        public DateTime Tarih
        {
            get => tarih;
            set => SetPropertyValue(nameof(Tarih), ref tarih, value);
        }

        
        public Magazalar Magaza
        {
            get => magaza;
            set => SetPropertyValue(nameof(Magaza), ref magaza, value);
        }
        public Urunler Urun
        {
            get => urun;
            set => SetPropertyValue(nameof(Urun), ref urun, value);
        }

        protected override void OnSaving()
        {

            if (a)
            {
                if (adet <= 0)
                {
                    throw new UserFriendlySecurityException("Geçerli bir stok değeri girin");
                }
                    editor = currentUser;
                    StokTakipMetodlari stokTakipMetodlari = new StokTakipMetodlari(Session);
                    stokTakipMetodlari.StokDegisim(this,urun,magaza);
                  
             }
               
         }

       }
}


