using System;
using System.Reflection;

namespace System.Web.Compilation
{
	// Token: 0x02000812 RID: 2066
	internal class BuildResultCustomString : BuildResultCompiledAssembly
	{
		// Token: 0x06006313 RID: 25363 RVA: 0x0015B723 File Offset: 0x00159923
		internal BuildResultCustomString()
		{
		}

		// Token: 0x06006314 RID: 25364 RVA: 0x0015B72B File Offset: 0x0015992B
		internal BuildResultCustomString(Assembly a, string customString) : base(a)
		{
			this._customString = customString;
		}

		// Token: 0x06006315 RID: 25365 RVA: 0x0015B73B File Offset: 0x0015993B
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultCustomString;
		}

		// Token: 0x06006316 RID: 25366 RVA: 0x0015B73E File Offset: 0x0015993E
		internal override void GetPreservedAttributes(PreservationFileReader pfr)
		{
			base.GetPreservedAttributes(pfr);
			this._customString = pfr.GetAttribute("customString");
		}

		// Token: 0x06006317 RID: 25367 RVA: 0x0015B758 File Offset: 0x00159958
		internal override void SetPreservedAttributes(PreservationFileWriter pfw)
		{
			base.SetPreservedAttributes(pfw);
			pfw.SetAttribute("customString", this._customString);
		}

		// Token: 0x17001C0D RID: 7181
		// (get) Token: 0x06006318 RID: 25368 RVA: 0x0015B772 File Offset: 0x00159972
		internal string CustomString
		{
			get
			{
				return this._customString;
			}
		}

		// Token: 0x0400336D RID: 13165
		private string _customString;
	}
}
