using PX.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAL.LeadsCustomization.DAC
{
    public class CROpportunityStandaloneExt : PXCacheExtension<PX.Objects.CR.Standalone.CROpportunity>
    {
        public static bool IsActive() => true;

        #region UsrMarketArea
        [PXDBString(10)]
        [PXUIField(DisplayName = "Market Area")]
        [AttributeSelector(Messages.Fields.MARKET_AREA_ATTR)]
        public virtual string UsrMarketArea { get; set; }
        public abstract class usrMarketArea : PX.Data.BQL.BqlString.Field<usrMarketArea> { }
        #endregion

        #region UsrEvaluationType
        [PXDBString(10)]
        [PXUIField(DisplayName = "Evaluation Type")]
        [AttributeSelector(Messages.Fields.EVAL_TYPE_ATTR)]
        public virtual string UsrEvaluationType { get; set; }
        public abstract class usrEvaluationType : PX.Data.BQL.BqlString.Field<usrEvaluationType> { }
        #endregion
    }

    public class CROpportunityExt : PXCacheExtension<PX.Objects.CR.CROpportunity>
    {
        public static bool IsActive() => true;

        #region UsrMarketArea
        [PXDBString(10, BqlField = typeof(CROpportunityStandaloneExt.usrMarketArea))]
        [PXUIField(DisplayName = "Market Area")]
        [AttributeSelector(Messages.Fields.MARKET_AREA_ATTR)]
        public virtual string UsrMarketArea { get; set; }
        public abstract class usrMarketArea : PX.Data.BQL.BqlString.Field<usrMarketArea> { }
        #endregion

        #region UsrEvaluationType
        [PXDBString(10, BqlField = typeof(CROpportunityStandaloneExt.usrEvaluationType))]
        [PXUIField(DisplayName = "Evaluation Type")]
        [AttributeSelector(Messages.Fields.EVAL_TYPE_ATTR)]
        public virtual string UsrEvaluationType { get; set; }
        public abstract class usrEvaluationType : PX.Data.BQL.BqlString.Field<usrEvaluationType> { }
        #endregion
    }


}
