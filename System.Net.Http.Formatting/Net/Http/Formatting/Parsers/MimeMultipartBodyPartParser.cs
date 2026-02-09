using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http.Headers;
using System.Net.Http.Properties;
using System.Web.Http;

namespace System.Net.Http.Formatting.Parsers
{
	// Token: 0x0200005F RID: 95
	internal class MimeMultipartBodyPartParser : IDisposable
	{
		// Token: 0x060002E0 RID: 736 RVA: 0x0000CDA1 File Offset: 0x0000AFA1
		public MimeMultipartBodyPartParser(HttpContent content, MultipartStreamProvider streamProvider) : this(content, streamProvider, long.MaxValue, 4096)
		{
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000CDBC File Offset: 0x0000AFBC
		public MimeMultipartBodyPartParser(HttpContent content, MultipartStreamProvider streamProvider, long maxMessageSize, int maxBodyPartHeaderSize)
		{
			string boundary = MimeMultipartBodyPartParser.ValidateArguments(content, maxMessageSize, true);
			this._mimeParser = new MimeMultipartParser(boundary, maxMessageSize);
			this._currentBodyPart = new MimeBodyPart(streamProvider, maxBodyPartHeaderSize);
			this._maxBodyPartHeaderSize = maxBodyPartHeaderSize;
			this._streamProvider = streamProvider;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000CE18 File Offset: 0x0000B018
		public static bool IsMimeMultipartContent(HttpContent content)
		{
			bool result;
			try
			{
				string text = MimeMultipartBodyPartParser.ValidateArguments(content, long.MaxValue, false);
				result = (text != null);
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000CE58 File Offset: 0x0000B058
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000D26C File Offset: 0x0000B46C
		public IEnumerable<MimeBodyPart> ParseBuffer(byte[] data, int bytesRead)
		{
			int bytesConsumed = 0;
			bool isFinal = false;
			if (bytesRead == 0)
			{
				this.CleanupCurrentBodyPart();
				throw new IOException(Resources.ReadAsMimeMultipartUnexpectedTermination);
			}
			this._currentBodyPart.Segments.Clear();
			while (bytesConsumed < bytesRead)
			{
				this._mimeStatus = this._mimeParser.ParseBuffer(data, bytesRead, ref bytesConsumed, out this._parsedBodyPart[0], out this._parsedBodyPart[1], out isFinal);
				if (this._mimeStatus != MimeMultipartParser.State.BodyPartCompleted && this._mimeStatus != MimeMultipartParser.State.NeedMoreData)
				{
					this.CleanupCurrentBodyPart();
					throw Error.InvalidOperation(Resources.ReadAsMimeMultipartParseError, new object[]
					{
						bytesConsumed,
						data
					});
				}
				if (this._isFirst)
				{
					if (this._mimeStatus == MimeMultipartParser.State.BodyPartCompleted)
					{
						this._isFirst = false;
					}
				}
				else
				{
					foreach (ArraySegment<byte> arraySegment in this._parsedBodyPart)
					{
						if (arraySegment.Count != 0)
						{
							if (this._bodyPartHeaderStatus != ParserState.Done)
							{
								int offset = arraySegment.Offset;
								this._bodyPartHeaderStatus = this._currentBodyPart.HeaderParser.ParseBuffer(arraySegment.Array, arraySegment.Count + arraySegment.Offset, ref offset);
								if (this._bodyPartHeaderStatus == ParserState.Done)
								{
									this._currentBodyPart.Segments.Add(new ArraySegment<byte>(arraySegment.Array, offset, arraySegment.Count + arraySegment.Offset - offset));
								}
								else if (this._bodyPartHeaderStatus != ParserState.NeedMoreData)
								{
									this.CleanupCurrentBodyPart();
									throw Error.InvalidOperation(Resources.ReadAsMimeMultipartHeaderParseError, new object[]
									{
										offset,
										arraySegment.Array
									});
								}
							}
							else
							{
								this._currentBodyPart.Segments.Add(arraySegment);
							}
						}
					}
					if (this._mimeStatus == MimeMultipartParser.State.BodyPartCompleted)
					{
						MimeBodyPart completed = this._currentBodyPart;
						completed.IsComplete = true;
						completed.IsFinal = isFinal;
						this._currentBodyPart = new MimeBodyPart(this._streamProvider, this._maxBodyPartHeaderSize);
						this._mimeStatus = MimeMultipartParser.State.NeedMoreData;
						this._bodyPartHeaderStatus = ParserState.NeedMoreData;
						yield return completed;
					}
					else
					{
						yield return this._currentBodyPart;
					}
				}
			}
			yield break;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000D297 File Offset: 0x0000B497
		protected void Dispose(bool disposing)
		{
			if (disposing)
			{
				this._mimeParser = null;
				this.CleanupCurrentBodyPart();
			}
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000D2AC File Offset: 0x0000B4AC
		private static string ValidateArguments(HttpContent content, long maxMessageSize, bool throwOnError)
		{
			if (maxMessageSize < 10L)
			{
				if (throwOnError)
				{
					throw Error.ArgumentMustBeGreaterThanOrEqualTo("maxMessageSize", maxMessageSize, 10);
				}
				return null;
			}
			else
			{
				MediaTypeHeaderValue contentType = content.Headers.ContentType;
				if (contentType == null)
				{
					if (throwOnError)
					{
						throw Error.Argument("content", Resources.ReadAsMimeMultipartArgumentNoContentType, new object[]
						{
							typeof(HttpContent).Name,
							"multipart/"
						});
					}
					return null;
				}
				else if (!contentType.MediaType.StartsWith("multipart", StringComparison.OrdinalIgnoreCase))
				{
					if (throwOnError)
					{
						throw Error.Argument("content", Resources.ReadAsMimeMultipartArgumentNoMultipart, new object[]
						{
							typeof(HttpContent).Name,
							"multipart/"
						});
					}
					return null;
				}
				else
				{
					string text = null;
					foreach (NameValueHeaderValue nameValueHeaderValue in contentType.Parameters)
					{
						if (nameValueHeaderValue.Name.Equals("boundary", StringComparison.OrdinalIgnoreCase))
						{
							text = FormattingUtilities.UnquoteToken(nameValueHeaderValue.Value);
							break;
						}
					}
					if (text != null)
					{
						return text;
					}
					if (throwOnError)
					{
						throw Error.Argument("content", Resources.ReadAsMimeMultipartArgumentNoBoundary, new object[]
						{
							typeof(HttpContent).Name,
							"multipart",
							"boundary"
						});
					}
					return null;
				}
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000D41C File Offset: 0x0000B61C
		private void CleanupCurrentBodyPart()
		{
			if (this._currentBodyPart != null)
			{
				this._currentBodyPart.Dispose();
				this._currentBodyPart = null;
			}
		}

		// Token: 0x04000135 RID: 309
		private const long DefaultMaxMessageSize = 9223372036854775807L;

		// Token: 0x04000136 RID: 310
		private const int DefaultMaxBodyPartHeaderSize = 4096;

		// Token: 0x04000137 RID: 311
		private MimeMultipartParser _mimeParser;

		// Token: 0x04000138 RID: 312
		private MimeMultipartParser.State _mimeStatus;

		// Token: 0x04000139 RID: 313
		private ArraySegment<byte>[] _parsedBodyPart = new ArraySegment<byte>[2];

		// Token: 0x0400013A RID: 314
		private MimeBodyPart _currentBodyPart;

		// Token: 0x0400013B RID: 315
		private bool _isFirst = true;

		// Token: 0x0400013C RID: 316
		private ParserState _bodyPartHeaderStatus;

		// Token: 0x0400013D RID: 317
		private int _maxBodyPartHeaderSize;

		// Token: 0x0400013E RID: 318
		private MultipartStreamProvider _streamProvider;
	}
}
