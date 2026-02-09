using System;
using System.Collections;

namespace System.Net.Mail
{
	// Token: 0x02000277 RID: 631
	internal static class SmtpAuthenticationManager
	{
		// Token: 0x060017A4 RID: 6052 RVA: 0x000788A0 File Offset: 0x00076AA0
		static SmtpAuthenticationManager()
		{
			SmtpAuthenticationManager.Register(new SmtpNegotiateAuthenticationModule());
			SmtpAuthenticationManager.Register(new SmtpNtlmAuthenticationModule());
			SmtpAuthenticationManager.Register(new SmtpDigestAuthenticationModule());
			SmtpAuthenticationManager.Register(new SmtpLoginAuthenticationModule());
		}

		// Token: 0x060017A5 RID: 6053 RVA: 0x000788D4 File Offset: 0x00076AD4
		internal static void Register(ISmtpAuthenticationModule module)
		{
			if (module == null)
			{
				throw new ArgumentNullException("module");
			}
			ArrayList obj = SmtpAuthenticationManager.modules;
			lock (obj)
			{
				SmtpAuthenticationManager.modules.Add(module);
			}
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x00078928 File Offset: 0x00076B28
		internal static ISmtpAuthenticationModule[] GetModules()
		{
			ArrayList obj = SmtpAuthenticationManager.modules;
			ISmtpAuthenticationModule[] result;
			lock (obj)
			{
				ISmtpAuthenticationModule[] array = new ISmtpAuthenticationModule[SmtpAuthenticationManager.modules.Count];
				SmtpAuthenticationManager.modules.CopyTo(0, array, 0, SmtpAuthenticationManager.modules.Count);
				result = array;
			}
			return result;
		}

		// Token: 0x040017E1 RID: 6113
		private static ArrayList modules = new ArrayList();
	}
}
