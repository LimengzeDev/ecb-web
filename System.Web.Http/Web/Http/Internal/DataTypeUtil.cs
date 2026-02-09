using System;
using System.ComponentModel.DataAnnotations;
using System.Security;

namespace System.Web.Http.Internal
{
	// Token: 0x020000A0 RID: 160
	[SecuritySafeCritical]
	internal static class DataTypeUtil
	{
		// Token: 0x06000398 RID: 920 RVA: 0x0000E828 File Offset: 0x0000CA28
		internal static string ToDataTypeName(this DataTypeAttribute attribute, Func<DataTypeAttribute, bool> isDataType = null)
		{
			if (isDataType == null)
			{
				isDataType = ((DataTypeAttribute t) => t.GetType().Equals(typeof(DataTypeAttribute)));
			}
			if (isDataType(attribute))
			{
				switch (attribute.DataType)
				{
				case DataType.DateTime:
					return DataTypeUtil.DateTimeTypeName;
				case DataType.Date:
					return DataTypeUtil.DateTypeName;
				case DataType.Time:
					return DataTypeUtil.TimeTypeName;
				case DataType.Duration:
					return DataTypeUtil.DurationTypeName;
				case DataType.PhoneNumber:
					return DataTypeUtil.PhoneNumberTypeName;
				case DataType.Currency:
					return DataTypeUtil.CurrencyTypeName;
				case DataType.Text:
					return DataTypeUtil.TextTypeName;
				case DataType.Html:
					return DataTypeUtil.HtmlTypeName;
				case DataType.MultilineText:
					return DataTypeUtil.MultiLineTextTypeName;
				case DataType.EmailAddress:
					return DataTypeUtil.EmailAddressTypeName;
				case DataType.Password:
					return DataTypeUtil.PasswordTypeName;
				case DataType.Url:
					return DataTypeUtil.UrlTypeName;
				case DataType.ImageUrl:
					return DataTypeUtil.ImageUrlTypeName;
				}
			}
			return attribute.GetDataTypeName();
		}

		// Token: 0x0400010B RID: 267
		internal static readonly string CurrencyTypeName = DataType.Currency.ToString();

		// Token: 0x0400010C RID: 268
		internal static readonly string DateTypeName = DataType.Date.ToString();

		// Token: 0x0400010D RID: 269
		internal static readonly string DateTimeTypeName = DataType.DateTime.ToString();

		// Token: 0x0400010E RID: 270
		internal static readonly string DurationTypeName = DataType.Duration.ToString();

		// Token: 0x0400010F RID: 271
		internal static readonly string EmailAddressTypeName = DataType.EmailAddress.ToString();

		// Token: 0x04000110 RID: 272
		internal static readonly string HtmlTypeName = DataType.Html.ToString();

		// Token: 0x04000111 RID: 273
		internal static readonly string ImageUrlTypeName = DataType.ImageUrl.ToString();

		// Token: 0x04000112 RID: 274
		internal static readonly string MultiLineTextTypeName = DataType.MultilineText.ToString();

		// Token: 0x04000113 RID: 275
		internal static readonly string PasswordTypeName = DataType.Password.ToString();

		// Token: 0x04000114 RID: 276
		internal static readonly string PhoneNumberTypeName = DataType.PhoneNumber.ToString();

		// Token: 0x04000115 RID: 277
		internal static readonly string TextTypeName = DataType.Text.ToString();

		// Token: 0x04000116 RID: 278
		internal static readonly string TimeTypeName = DataType.Time.ToString();

		// Token: 0x04000117 RID: 279
		internal static readonly string UrlTypeName = DataType.Url.ToString();
	}
}
