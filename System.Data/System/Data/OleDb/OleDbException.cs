using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;

namespace System.Data.OleDb
{
	// Token: 0x02000250 RID: 592
	[Serializable]
	public sealed class OleDbException : DbException
	{
		// Token: 0x060025AB RID: 9643 RVA: 0x00101CE4 File Offset: 0x001010E4
		internal OleDbException(string message, OleDbHResult errorCode, Exception inner) : base(message, inner)
		{
			base.HResult = (int)errorCode;
			this.oledbErrors = new OleDbErrorCollection(null);
		}

		// Token: 0x060025AC RID: 9644 RVA: 0x00101D0C File Offset: 0x0010110C
		internal OleDbException(OleDbException previous, Exception inner) : base(previous.Message, inner)
		{
			base.HResult = previous.ErrorCode;
			this.oledbErrors = previous.oledbErrors;
		}

		// Token: 0x060025AD RID: 9645 RVA: 0x00101D40 File Offset: 0x00101140
		private OleDbException(string message, Exception inner, string source, OleDbHResult errorCode, OleDbErrorCollection errors) : base(message, inner)
		{
			this.Source = source;
			base.HResult = (int)errorCode;
			this.oledbErrors = errors;
		}

		// Token: 0x060025AE RID: 9646 RVA: 0x00101D6C File Offset: 0x0010116C
		private OleDbException(SerializationInfo si, StreamingContext sc) : base(si, sc)
		{
			this.oledbErrors = (OleDbErrorCollection)si.GetValue("oledbErrors", typeof(OleDbErrorCollection));
		}

		// Token: 0x060025AF RID: 9647 RVA: 0x00101DA4 File Offset: 0x001011A4
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		public override void GetObjectData(SerializationInfo si, StreamingContext context)
		{
			if (si == null)
			{
				throw new ArgumentNullException("si");
			}
			si.AddValue("oledbErrors", this.oledbErrors, typeof(OleDbErrorCollection));
			base.GetObjectData(si, context);
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x060025B0 RID: 9648 RVA: 0x00101DE4 File Offset: 0x001011E4
		[TypeConverter(typeof(OleDbException.ErrorCodeConverter))]
		public override int ErrorCode
		{
			get
			{
				return base.ErrorCode;
			}
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x060025B1 RID: 9649 RVA: 0x00101DF8 File Offset: 0x001011F8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public OleDbErrorCollection Errors
		{
			get
			{
				OleDbErrorCollection oleDbErrorCollection = this.oledbErrors;
				if (oleDbErrorCollection == null)
				{
					return new OleDbErrorCollection(null);
				}
				return oleDbErrorCollection;
			}
		}

		// Token: 0x060025B2 RID: 9650 RVA: 0x00101E18 File Offset: 0x00101218
		internal bool ShouldSerializeErrors()
		{
			OleDbErrorCollection oleDbErrorCollection = this.oledbErrors;
			return oleDbErrorCollection != null && 0 < oleDbErrorCollection.Count;
		}

		// Token: 0x060025B3 RID: 9651 RVA: 0x00101E3C File Offset: 0x0010123C
		internal static OleDbException CreateException(UnsafeNativeMethods.IErrorInfo errorInfo, OleDbHResult errorCode, Exception inner)
		{
			OleDbErrorCollection oleDbErrorCollection = new OleDbErrorCollection(errorInfo);
			string text = null;
			string text2 = null;
			if (errorInfo != null)
			{
				OleDbHResult a = errorInfo.GetDescription(out text);
				Bid.Trace("<oledb.IErrorInfo.GetDescription|API|OS|RET> %08X{HRESULT}, Description='%ls'\n", a, text);
				a = errorInfo.GetSource(out text2);
				Bid.Trace("<oledb.IErrorInfo.GetSource|API|OS|RET> %08X{HRESULT}, Source='%ls'\n", a, text2);
			}
			int count = oleDbErrorCollection.Count;
			if (0 < oleDbErrorCollection.Count)
			{
				StringBuilder stringBuilder = new StringBuilder();
				if (text != null && text != oleDbErrorCollection[0].Message)
				{
					stringBuilder.Append(text.TrimEnd(ODB.ErrorTrimCharacters));
					if (1 < count)
					{
						stringBuilder.Append(Environment.NewLine);
					}
				}
				for (int i = 0; i < count; i++)
				{
					if (0 < i)
					{
						stringBuilder.Append(Environment.NewLine);
					}
					stringBuilder.Append(oleDbErrorCollection[i].Message.TrimEnd(ODB.ErrorTrimCharacters));
				}
				text = stringBuilder.ToString();
			}
			if (ADP.IsEmpty(text))
			{
				text = ODB.NoErrorMessage(errorCode);
			}
			return new OleDbException(text, inner, text2, errorCode, oleDbErrorCollection);
		}

		// Token: 0x060025B4 RID: 9652 RVA: 0x00101F3C File Offset: 0x0010133C
		internal static OleDbException CombineExceptions(List<OleDbException> exceptions)
		{
			if (1 < exceptions.Count)
			{
				OleDbErrorCollection oleDbErrorCollection = new OleDbErrorCollection(null);
				StringBuilder stringBuilder = new StringBuilder();
				foreach (OleDbException ex in exceptions)
				{
					oleDbErrorCollection.AddRange(ex.Errors);
					stringBuilder.Append(ex.Message);
					stringBuilder.Append(Environment.NewLine);
				}
				return new OleDbException(stringBuilder.ToString(), null, exceptions[0].Source, (OleDbHResult)exceptions[0].ErrorCode, oleDbErrorCollection);
			}
			return exceptions[0];
		}

		// Token: 0x04001602 RID: 5634
		private OleDbErrorCollection oledbErrors;

		// Token: 0x0200040E RID: 1038
		internal sealed class ErrorCodeConverter : Int32Converter
		{
			// Token: 0x060035DF RID: 13791 RVA: 0x00148600 File Offset: 0x00147A00
			public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
			{
				if (destinationType == null)
				{
					throw ADP.ArgumentNull("destinationType");
				}
				if (destinationType == typeof(string) && value != null && value is int)
				{
					return ODB.ELookup((OleDbHResult)value);
				}
				return base.ConvertTo(context, culture, value, destinationType);
			}
		}
	}
}
