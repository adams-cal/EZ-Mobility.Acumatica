// Decompiled with JetBrains decompiler
// Type: IGLMTaxCategory.DAC.IGLMSOOrderExt
// Assembly: IGLMTaxCategory, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;

using PX.Data;
using PX.Data.BQL;
using PX.Objects.CR;
using PX.Objects.SO;
using PX.Objects.TX;

namespace CALTaxCategory.DAC
{
    [PXTable(typeof(SOOrder.orderType), typeof(SOOrder.orderNbr), IsOptional = true)]
    [Serializable]
    public class CALTXC_SOOrder : PXCacheExtension<SOOrder>, IBqlTable
    {
        public static Boolean IsActive()
            => true;

        /*****************************************************************************************************************************************************************************************************/

        [PXDBBool]
        [PXDefault(false, PersistingCheck = PXPersistingCheck.Nothing)]
        [PXUIField(DisplayName = Messages.Fields.PrescriptionProvided)]
        public Boolean? PrescriptionProvided { get; set; }
        public abstract class prescriptionProvided : BqlBool.Field<prescriptionProvided> { }

        [PXDBString(10, IsUnicode = true)]
        [PXDefault(typeof(Search<Location.cTaxZoneID, Where<Location.bAccountID, Equal<Current<SOOrder.customerID>>, And<Location.locationID, Equal<Current<SOOrder.customerLocationID>>>>>))]
        [PXUIField(DisplayName = "Tax Zone")]
        [PXSelector(typeof(Search<TaxZone.taxZoneID>), CacheGlobal = true, DescriptionField = typeof(TaxZone.descr))]
        public String TaxZoneID { get; set; }
        public abstract class taxZoneID : BqlString.Field<taxZoneID> { }

        /*****************************************************************************************************************************************************************************************************/

        #region **** Acumatica Audit Fields ****
        [PXDBTimestamp]
        public virtual Byte[] Tstamp { get; set; }
        public abstract class tstamp : BqlByteArray.Field<tstamp> { }
        #endregion
    }
}
