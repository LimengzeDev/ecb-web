using System;
using System.Globalization;

namespace System.Net.Http.Headers
{
	// Token: 0x0200002C RID: 44
	public class ProductInfoHeaderValue : ICloneable
	{
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000A648 File Offset: 0x00008848
		public ProductHeaderValue Product
		{
			get
			{
				return this.product;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000285 RID: 645 RVA: 0x0000A650 File Offset: 0x00008850
		public string Comment
		{
			get
			{
				return this.comment;
			}
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000A658 File Offset: 0x00008858
		public ProductInfoHeaderValue(string productName, string productVersion) : this(new ProductHeaderValue(productName, productVersion))
		{
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000A667 File Offset: 0x00008867
		public ProductInfoHeaderValue(ProductHeaderValue product)
		{
			if (product == null)
			{
				throw new ArgumentNullException("product");
			}
			this.product = product;
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000A684 File Offset: 0x00008884
		public ProductInfoHeaderValue(string comment)
		{
			HeaderUtilities.CheckValidComment(comment, "comment");
			this.comment = comment;
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000A69E File Offset: 0x0000889E
		private ProductInfoHeaderValue(ProductInfoHeaderValue source)
		{
			this.product = source.product;
			this.comment = source.comment;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000A6BE File Offset: 0x000088BE
		private ProductInfoHeaderValue()
		{
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000A6C6 File Offset: 0x000088C6
		public override string ToString()
		{
			if (this.product == null)
			{
				return this.comment;
			}
			return this.product.ToString();
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000A6E4 File Offset: 0x000088E4
		public override bool Equals(object obj)
		{
			ProductInfoHeaderValue productInfoHeaderValue = obj as ProductInfoHeaderValue;
			if (productInfoHeaderValue == null)
			{
				return false;
			}
			if (this.product == null)
			{
				return string.CompareOrdinal(this.comment, productInfoHeaderValue.comment) == 0;
			}
			return this.product.Equals(productInfoHeaderValue.product);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000A72B File Offset: 0x0000892B
		public override int GetHashCode()
		{
			if (this.product == null)
			{
				return this.comment.GetHashCode();
			}
			return this.product.GetHashCode();
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000A74C File Offset: 0x0000894C
		public static ProductInfoHeaderValue Parse(string input)
		{
			int num = 0;
			object obj = ProductInfoHeaderParser.SingleValueParser.ParseValue(input, null, ref num);
			if (num < input.Length)
			{
				throw new FormatException(string.Format(CultureInfo.InvariantCulture, SR.net_http_headers_invalid_value, new object[]
				{
					input.Substring(num)
				}));
			}
			return (ProductInfoHeaderValue)obj;
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000A7A0 File Offset: 0x000089A0
		public static bool TryParse(string input, out ProductInfoHeaderValue parsedValue)
		{
			int num = 0;
			parsedValue = null;
			object obj;
			if (!ProductInfoHeaderParser.SingleValueParser.TryParseValue(input, null, ref num, out obj))
			{
				return false;
			}
			if (num < input.Length)
			{
				return false;
			}
			parsedValue = (ProductInfoHeaderValue)obj;
			return true;
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000A7DC File Offset: 0x000089DC
		internal static int GetProductInfoLength(string input, int startIndex, out ProductInfoHeaderValue parsedValue)
		{
			parsedValue = null;
			if (string.IsNullOrEmpty(input) || startIndex >= input.Length)
			{
				return 0;
			}
			string text = null;
			ProductHeaderValue productHeaderValue = null;
			int num2;
			if (input[startIndex] == '(')
			{
				int num = 0;
				if (HttpRuleParser.GetCommentLength(input, startIndex, out num) != HttpParseResult.Parsed)
				{
					return 0;
				}
				text = input.Substring(startIndex, num);
				num2 = startIndex + num;
				num2 += HttpRuleParser.GetWhitespaceLength(input, num2);
			}
			else
			{
				int productLength = ProductHeaderValue.GetProductLength(input, startIndex, out productHeaderValue);
				if (productLength == 0)
				{
					return 0;
				}
				num2 = startIndex + productLength;
			}
			parsedValue = new ProductInfoHeaderValue();
			parsedValue.product = productHeaderValue;
			parsedValue.comment = text;
			return num2 - startIndex;
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000A868 File Offset: 0x00008A68
		object ICloneable.Clone()
		{
			return new ProductInfoHeaderValue(this);
		}

		// Token: 0x040000BA RID: 186
		private ProductHeaderValue product;

		// Token: 0x040000BB RID: 187
		private string comment;
	}
}
