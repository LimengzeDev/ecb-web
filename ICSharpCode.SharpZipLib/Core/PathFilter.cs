using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Core
{
	// Token: 0x0200001A RID: 26
	public class PathFilter : IScanFilter
	{
		// Token: 0x060000C2 RID: 194 RVA: 0x000077E0 File Offset: 0x000067E0
		public PathFilter(string filter)
		{
			this.nameFilter_ = new NameFilter(filter);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00007800 File Offset: 0x00006800
		public virtual bool IsMatch(string name)
		{
			bool result = false;
			if (name != null)
			{
				string name2 = (name.Length > 0) ? Path.GetFullPath(name) : "";
				result = this.nameFilter_.IsMatch(name2);
			}
			return result;
		}

		// Token: 0x04000082 RID: 130
		private NameFilter nameFilter_;
	}
}
