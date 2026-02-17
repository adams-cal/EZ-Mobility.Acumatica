using CALQuickProcess.DAC;
using PX.Data;
using PX.Objects.CS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAL.QuickProcess.Graph
{
    public class BranchMaintExt : PXGraphExtension<BranchMaint>
    {
        public static bool IsActive() => true;
        protected void BranchBAccount_BranchID_CommandPreparing(PXCache sender, PXCommandPreparingEventArgs e)
        {
            if ((e.Operation & PXDBOperation.Command) != PXDBOperation.Select && e.Table != typeof(CALQPC_Branch))
            {
                e.Cancel = true;
            }
            else if ((e.Operation & PXDBOperation.Command) == PXDBOperation.Update && e.Value == null && e.Row != null)
            {
                decimal? ident = PXDatabase.SelectIdentity<PX.Objects.GL.Branch>(typeof(PX.Objects.GL.Branch.branchID).Name);
                if (ident != null && ident.Value > 0)
                {
                    sender.SetValue<CALQPC_BranchBAccount.branchID>(e.Row, Convert.ToInt32(ident));
                    e.Value = ident;
                }
            }
        }

        protected void BranchBAccount_BAccountID_CommandPreparing(PXCache sender, PXCommandPreparingEventArgs e)
        {
            if (((e.Operation & PXDBOperation.Command) == PXDBOperation.Update)
                && sender.GetValue<CALQPC_BranchBAccount.branchID>(e.Row) == null && e.Row != null)
            {
                decimal? ident = PXDatabase.SelectIdentity<PX.Objects.GL.Branch>(typeof(PX.Objects.GL.Branch.branchID).Name);
                if (ident != null && ident.Value > 0)
                {
                    sender.SetValue<CALQPC_BranchBAccount.branchID>(e.Row, Convert.ToInt32(ident));
                }
            }
        }
    }

}
