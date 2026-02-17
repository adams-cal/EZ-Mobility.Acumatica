// Decompiled with JetBrains decompiler
// Type: IGLMTaxCategory.IGLMTaxCategoryOpportunityMaintExt
// Assembly: IGLMTaxCategory, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;

using PX.Data;
using PX.Objects.CR;
using PX.Objects.CS;
using PX.Objects.FS;

using CALTaxCategory.DAC;

namespace CALTaxCategory
{
    public class TaxCategoryOpportunityMaintExt : PXGraphExtension<SM_OpportunityMaint_DBox, OpportunityMaint>
    {
        public static Boolean IsActive()
            => PXAccess.FeatureInstalled<FeaturesSet.serviceManagementModule>();

        /*****************************************************************************************************************************************************************************************************/

        /// <summary>OnAfterServiceOrderLineInsert base method for PXOverride.</summary>
        public delegate void OnAfterServiceOrderLineInsertDelegate( PXCache cacheSrvOrdLine, FSSODet srvOrdLine, PXCache sourceLineCache, Object sourceLine );

        /*****************************************************************************************************************************************************************************************************/

        [PXOverride]
        public virtual void OnAfterServiceOrderLineInsert( PXCache cacheSrvOrdLine, FSSODet srvOrdLine, PXCache sourceLineCache, Object sourceLine, OnAfterServiceOrderLineInsertDelegate baseMethod )
        {
            baseMethod(cacheSrvOrdLine, srvOrdLine, sourceLineCache, sourceLine);

            return;

            var srvOrder = FSSODet.FK.ServiceOrder.FindParent(this.Base, srvOrdLine);
            var extCROpportunity = Base.Opportunity.Current.GetExtension<CALTXC_CROpportunity>();
            var extFSServiceOrder = srvOrder.GetExtension<CALTXC_FSServiceOrder>();
            var products = (CROpportunityProducts)sourceLine;

            if ( srvOrdLine.InventoryID == null )
                return;

            var grfServiceOrderEntry = PXGraph.CreateInstance<ServiceOrderEntry>();

            if ( products.NoteID == srvOrdLine.NoteID ) {
                srvOrdLine.TaxCategoryID = HelperMethods.GetAltTaxCategoryID(grfServiceOrderEntry, srvOrdLine.InventoryID);
                grfServiceOrderEntry.ServiceOrderDetails.Update(srvOrdLine);
            }
            extFSServiceOrder.PrescriptionProvided = extCROpportunity.PrescriptionProvided;
        }
    }
}
