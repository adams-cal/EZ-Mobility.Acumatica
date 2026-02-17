// Decompiled with JetBrains decompiler
// Type: IGLMTaxCategory.IGLMSMSOOrderEntryExt
// Assembly: IGLMTaxCategory, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
using System;
using System.Collections.Generic;
using System.Linq;

using PX.Data;
using PX.Data.BQL;
using PX.Data.BQL.Fluent;
using PX.Objects.FS;
using PX.Objects.SO;

using CALTaxCategory.DAC;

namespace CALTaxCategory
{
    public class SMSOOrderEntryExt : PXGraphExtension<SM_SOOrderEntry, SOOrderEntry>
    {
        public static Boolean IsActive()
            => true;

        /*****************************************************************************************************************************************************************************************************/

        /// <summary>CreateInvoice base method for PXOverride.</summary>
        public delegate void CreateInvoiceDelegate( PXGraph graphProcess, List<DocLineExt> docLines, Int16 invtMult, DateTime? invoiceDate, String invoiceFinPeriodID, OnDocumentHeaderInsertedDelegate onDocumentHeaderInserted, OnTransactionInsertedDelegate onTransactionInserted, PXQuickProcess.ActionFlow quickProcessFlow );

        /*****************************************************************************************************************************************************************************************************/

        [PXOverride]
        public virtual void CreateInvoice( PXGraph invoiceGraph, List<DocLineExt> docLines, Int16 invtMult, DateTime? invoiceDate, String invoiceFinPeriodID, OnDocumentHeaderInsertedDelegate onDocumentHeaderInserted, OnTransactionInsertedDelegate onTransactionInserted, PXQuickProcess.ActionFlow quickProcessFlow, CreateInvoiceDelegate baseMethod )
        {
            baseMethod(invoiceGraph, docLines, invtMult, invoiceDate, invoiceFinPeriodID, onDocumentHeaderInserted, onTransactionInserted, quickProcessFlow);

            var order = this.Base.Document.Current;
            var svcOrder = docLines?.FirstOrDefault()?.fsServiceOrder;

            if ( order is null || svcOrder is null )
                return;

            var orderExt = order.GetExtension<CALTXC_SOOrder>();
            var svcOrderExt = svcOrder.GetExtension<CALTXC_FSServiceOrder>();

            if ( orderExt.PrescriptionProvided != svcOrderExt.PrescriptionProvided ) {
                orderExt.PrescriptionProvided = svcOrderExt.PrescriptionProvided;
                this.Base.Document.Update(order);
            }
        }
    }
}