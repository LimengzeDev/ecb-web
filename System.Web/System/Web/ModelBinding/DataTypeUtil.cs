using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	// Token: 0x0200064A RID: 1610
	internal static class DataTypeUtil
	{
		// Token: 0x06004F8E RID: 20366 RVA: 0x00114260 File Offset: 0x00112460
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
				case DataType.CreditCard:
					return DataTypeUtil.CreditCardTypeName;
				case DataType.PostalCode:
					return DataTypeUtil.PostalCodeTypeName;
				case DataType.Upload:
					return DataTypeUtil.UploadTypeName;
				}
			}
			return attribute.GetDataTypeName();
		}

		// Token: 0x04002A76 RID: 10870
		internal static readonly string CurrencyTypeName = DataType.Currency.ToString();

		// Token: 0x04002A77 RID: 10871
		internal static readonly string DateTypeName = DataType.Date.ToString();

		// Token: 0x04002A78 RID: 10872
		internal static readonly string DateTimeTypeName = DataType.DateTime.ToString();

		// Token: 0x04002A79 RID: 10873
		internal static readonly string DurationTypeName = DataType.Duration.ToString();

		// Token: 0x04002A7A RID: 10874
		internal static readonly string EmailAddressTypeName = DataType.EmailAddress.ToString();

		// Token: 0x04002A7B RID: 10875
		internal static readonly string HtmlTypeName = DataType.Html.ToString();

		// Token: 0x04002A7C RID: 10876
		internal static readonly string ImageUrlTypeName = DataType.ImageUrl.ToString();

		// Token: 0x04002A7D RID: 10877
		internal static readonly string MultiLineTextTypeName = DataType.MultilineText.ToString();

		// Token: 0x04002A7E RID: 10878
		internal static readonly string PasswordTypeName = DataType.Password.ToString();

		// Token: 0x04002A7F RID: 10879
		internal static readonly string PhoneNumberTypeName = DataType.PhoneNumber.ToString();

		// Token: 0x04002A80 RID: 10880
		internal static readonly string TextTypeName = DataType.Text.ToString();

		// Token: 0x04002A81 RID: 10881
		internal static readonly string TimeTypeName = DataType.Time.ToString();

		// Token: 0x04002A82 RID: 10882
		internal static readonly string UrlTypeName = DataType.Url.ToString();

		// Token: 0x04002A83 RID: 10883
		internal static readonly string CreditCardTypeName = DataType.CreditCard.ToString();

		// Token: 0x04002A84 RID: 10884
		internal static readonly string PostalCodeTypeName = DataType.PostalCode.ToString();

		// Token: 0x04002A85 RID: 10885
		internal static readonly string UploadTypeName = DataType.Upload.ToString();
	}
}
