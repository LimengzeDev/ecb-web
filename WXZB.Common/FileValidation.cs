using System;
using System.Web.UI.WebControls;

namespace WXZB.Common
{
	// Token: 0x0200000D RID: 13
	public class FileValidation
	{
		// Token: 0x06000005 RID: 5 RVA: 0x000023B4 File Offset: 0x000005B4
		public static bool IsAllowedExtension(FileUpload fu, FileExtension[] fileEx)
		{
			byte[] array = new byte[2];
			fu.PostedFile.InputStream.Read(array, 0, 2);
			string b = "";
			if (array != null && array.Length > 0)
			{
				b = array[0].ToString() + array[1].ToString();
			}
			bool result = false;
			foreach (FileExtension fileExtension in fileEx)
			{
				int num = (int)fileExtension;
				if (num.ToString() == b)
				{
					result = true;
					break;
				}
			}
			return result;
		}
	}
}
