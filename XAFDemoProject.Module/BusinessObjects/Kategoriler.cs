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

    public class Kategoriler : BaseObject
    { 
        public Kategoriler(Session session)
            : base(session)
        {
        }
        public override void AfterConstruction()
        {
            base.AfterConstruction();
            
        }


        string name;

        [Size(SizeAttribute.DefaultStringMappingFieldSize)]
        public string Name
        {
            get => name;
            set => SetPropertyValue(nameof(Name), ref name, value);
        }
        
        
        protected override void OnSaving()
        {
            base.OnSaving();
            if (Session.IsNewObject(this))
            {
                var existingKategoriler = Session.FindObject<Kategoriler>(CriteriaOperator.Parse("Name = ?", Name));
                if (existingKategoriler != null && existingKategoriler != this)
                {
                    throw new UserFriendlyException("Bu ürüne ait bir Kategori kaydı zaten mevcut.");
                }
            }
        }
    }
    
}