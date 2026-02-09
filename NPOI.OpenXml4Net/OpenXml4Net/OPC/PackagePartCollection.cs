using System;
using System.Collections.Generic;
using System.Text;

namespace NPOI.OpenXml4Net.OPC
{
	// Token: 0x02000020 RID: 32
	public class PackagePartCollection : SortedList<PackagePartName, PackagePart>
	{
		// Token: 0x06000159 RID: 345 RVA: 0x00006724 File Offset: 0x00004924
		public PackagePart Put(PackagePartName partName, PackagePart part)
		{
			string[] array = partName.URI.OriginalString.Split(new char[]
			{
				PackagingUriHelper.FORWARD_SLASH_CHAR
			});
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in array)
			{
				if (!text.Equals(""))
				{
					stringBuilder.Append(PackagingUriHelper.FORWARD_SLASH_CHAR);
				}
				stringBuilder.Append(text);
				if (this.registerPartNameStr.Contains(stringBuilder.ToString()))
				{
					throw new InvalidOperationException("You can't add a part with a part name derived from another part ! [M1.11]");
				}
			}
			this.registerPartNameStr.Add(partName.Name);
			base[partName] = part;
			return part;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x000067D1 File Offset: 0x000049D1
		public new void Remove(PackagePartName key)
		{
			this.registerPartNameStr.Remove(key.Name);
			base.Remove(key);
		}

		// Token: 0x040000A5 RID: 165
		private static long serialVersionUID = 2515031135957635515L;

		// Token: 0x040000A6 RID: 166
		private List<string> registerPartNameStr = new List<string>();
	}
}
