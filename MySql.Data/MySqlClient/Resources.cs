using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200002F RID: 47
	[DebuggerNonUserCode]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
	internal class Resources
	{
		// Token: 0x06000257 RID: 599 RVA: 0x0000FC6C File Offset: 0x0000EC6C
		internal Resources()
		{
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000258 RID: 600 RVA: 0x0000FC74 File Offset: 0x0000EC74
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("MySql.Data.MySqlClient.Properties.Resources", typeof(Resources).Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000FCB3 File Offset: 0x0000ECB3
		// (set) Token: 0x0600025A RID: 602 RVA: 0x0000FCBA File Offset: 0x0000ECBA
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600025B RID: 603 RVA: 0x0000FCC2 File Offset: 0x0000ECC2
		internal static string AdapterIsNull
		{
			get
			{
				return Resources.ResourceManager.GetString("AdapterIsNull", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000FCD8 File Offset: 0x0000ECD8
		internal static string AdapterSelectIsNull
		{
			get
			{
				return Resources.ResourceManager.GetString("AdapterSelectIsNull", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000FCEE File Offset: 0x0000ECEE
		internal static string BadVersionFormat
		{
			get
			{
				return Resources.ResourceManager.GetString("BadVersionFormat", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600025E RID: 606 RVA: 0x0000FD04 File Offset: 0x0000ED04
		internal static string BufferCannotBeNull
		{
			get
			{
				return Resources.ResourceManager.GetString("BufferCannotBeNull", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0000FD1A File Offset: 0x0000ED1A
		internal static string BufferNotLargeEnough
		{
			get
			{
				return Resources.ResourceManager.GetString("BufferNotLargeEnough", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0000FD30 File Offset: 0x0000ED30
		internal static string CancelNeeds50
		{
			get
			{
				return Resources.ResourceManager.GetString("CancelNeeds50", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000261 RID: 609 RVA: 0x0000FD46 File Offset: 0x0000ED46
		internal static string CancelNotSupported
		{
			get
			{
				return Resources.ResourceManager.GetString("CancelNotSupported", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000FD5C File Offset: 0x0000ED5C
		internal static string CBMultiTableNotSupported
		{
			get
			{
				return Resources.ResourceManager.GetString("CBMultiTableNotSupported", Resources.resourceCulture);
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000263 RID: 611 RVA: 0x0000FD72 File Offset: 0x0000ED72
		internal static string CBNoKeyColumn
		{
			get
			{
				return Resources.ResourceManager.GetString("CBNoKeyColumn", Resources.resourceCulture);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000264 RID: 612 RVA: 0x0000FD88 File Offset: 0x0000ED88
		internal static string ChaosNotSupported
		{
			get
			{
				return Resources.ResourceManager.GetString("ChaosNotSupported", Resources.resourceCulture);
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000265 RID: 613 RVA: 0x0000FD9E File Offset: 0x0000ED9E
		internal static string CommandTextNotInitialized
		{
			get
			{
				return Resources.ResourceManager.GetString("CommandTextNotInitialized", Resources.resourceCulture);
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000FDB4 File Offset: 0x0000EDB4
		internal static string ConnectionAlreadyOpen
		{
			get
			{
				return Resources.ResourceManager.GetString("ConnectionAlreadyOpen", Resources.resourceCulture);
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000267 RID: 615 RVA: 0x0000FDCA File Offset: 0x0000EDCA
		internal static string ConnectionBroken
		{
			get
			{
				return Resources.ResourceManager.GetString("ConnectionBroken", Resources.resourceCulture);
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000268 RID: 616 RVA: 0x0000FDE0 File Offset: 0x0000EDE0
		internal static string ConnectionMustBeOpen
		{
			get
			{
				return Resources.ResourceManager.GetString("ConnectionMustBeOpen", Resources.resourceCulture);
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000269 RID: 617 RVA: 0x0000FDF6 File Offset: 0x0000EDF6
		internal static string ConnectionNotOpen
		{
			get
			{
				return Resources.ResourceManager.GetString("ConnectionNotOpen", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600026A RID: 618 RVA: 0x0000FE0C File Offset: 0x0000EE0C
		internal static string ConnectionNotSet
		{
			get
			{
				return Resources.ResourceManager.GetString("ConnectionNotSet", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600026B RID: 619 RVA: 0x0000FE22 File Offset: 0x0000EE22
		internal static string CountCannotBeNegative
		{
			get
			{
				return Resources.ResourceManager.GetString("CountCannotBeNegative", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000FE38 File Offset: 0x0000EE38
		internal static string CSNoSetLength
		{
			get
			{
				return Resources.ResourceManager.GetString("CSNoSetLength", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600026D RID: 621 RVA: 0x0000FE4E File Offset: 0x0000EE4E
		internal static string DataReaderOpen
		{
			get
			{
				return Resources.ResourceManager.GetString("DataReaderOpen", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000FE64 File Offset: 0x0000EE64
		internal static string DistributedTxnNotSupported
		{
			get
			{
				return Resources.ResourceManager.GetString("DistributedTxnNotSupported", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600026F RID: 623 RVA: 0x0000FE7A File Offset: 0x0000EE7A
		internal static string ErrorCreatingSocket
		{
			get
			{
				return Resources.ResourceManager.GetString("ErrorCreatingSocket", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000FE90 File Offset: 0x0000EE90
		internal static string FromAndLengthTooBig
		{
			get
			{
				return Resources.ResourceManager.GetString("FromAndLengthTooBig", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000271 RID: 625 RVA: 0x0000FEA6 File Offset: 0x0000EEA6
		internal static string FromIndexMustBeValid
		{
			get
			{
				return Resources.ResourceManager.GetString("FromIndexMustBeValid", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000FEBC File Offset: 0x0000EEBC
		internal static string HardProcQuery
		{
			get
			{
				return Resources.ResourceManager.GetString("HardProcQuery", Resources.resourceCulture);
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000273 RID: 627 RVA: 0x0000FED2 File Offset: 0x0000EED2
		internal static string ImproperValueFormat
		{
			get
			{
				return Resources.ResourceManager.GetString("ImproperValueFormat", Resources.resourceCulture);
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000FEE8 File Offset: 0x0000EEE8
		internal static string IncorrectTransmission
		{
			get
			{
				return Resources.ResourceManager.GetString("IncorrectTransmission", Resources.resourceCulture);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000275 RID: 629 RVA: 0x0000FEFE File Offset: 0x0000EEFE
		internal static string IndexAndLengthTooBig
		{
			get
			{
				return Resources.ResourceManager.GetString("IndexAndLengthTooBig", Resources.resourceCulture);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0000FF14 File Offset: 0x0000EF14
		internal static string IndexMustBeValid
		{
			get
			{
				return Resources.ResourceManager.GetString("IndexMustBeValid", Resources.resourceCulture);
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000277 RID: 631 RVA: 0x0000FF2A File Offset: 0x0000EF2A
		internal static string InvalidProcName
		{
			get
			{
				return Resources.ResourceManager.GetString("InvalidProcName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0000FF40 File Offset: 0x0000EF40
		internal static string KeywordNoNull
		{
			get
			{
				return Resources.ResourceManager.GetString("KeywordNoNull", Resources.resourceCulture);
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000279 RID: 633 RVA: 0x0000FF56 File Offset: 0x0000EF56
		internal static string KeywordNotSupported
		{
			get
			{
				return Resources.ResourceManager.GetString("KeywordNotSupported", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600027A RID: 634 RVA: 0x0000FF6C File Offset: 0x0000EF6C
		internal static string MixingUpdatedRowSource
		{
			get
			{
				return Resources.ResourceManager.GetString("MixingUpdatedRowSource", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600027B RID: 635 RVA: 0x0000FF82 File Offset: 0x0000EF82
		internal static string MultipleConnectionsInTransactionNotSupported
		{
			get
			{
				return Resources.ResourceManager.GetString("MultipleConnectionsInTransactionNotSupported", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000FF98 File Offset: 0x0000EF98
		internal static string NamedPipeNoSeek
		{
			get
			{
				return Resources.ResourceManager.GetString("NamedPipeNoSeek", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600027D RID: 637 RVA: 0x0000FFAE File Offset: 0x0000EFAE
		internal static string NamedPipeNoSetLength
		{
			get
			{
				return Resources.ResourceManager.GetString("NamedPipeNoSetLength", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000FFC4 File Offset: 0x0000EFC4
		internal static string NextResultIsClosed
		{
			get
			{
				return Resources.ResourceManager.GetString("NextResultIsClosed", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600027F RID: 639 RVA: 0x0000FFDA File Offset: 0x0000EFDA
		internal static string NoBodiesAndTypeNotSet
		{
			get
			{
				return Resources.ResourceManager.GetString("NoBodiesAndTypeNotSet", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000FFF0 File Offset: 0x0000EFF0
		internal static string NoNestedTransactions
		{
			get
			{
				return Resources.ResourceManager.GetString("NoNestedTransactions", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000281 RID: 641 RVA: 0x00010006 File Offset: 0x0000F006
		internal static string ObjectDisposed
		{
			get
			{
				return Resources.ResourceManager.GetString("ObjectDisposed", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0001001C File Offset: 0x0000F01C
		internal static string OffsetCannotBeNegative
		{
			get
			{
				return Resources.ResourceManager.GetString("OffsetCannotBeNegative", Resources.resourceCulture);
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000283 RID: 643 RVA: 0x00010032 File Offset: 0x0000F032
		internal static string OffsetMustBeValid
		{
			get
			{
				return Resources.ResourceManager.GetString("OffsetMustBeValid", Resources.resourceCulture);
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000284 RID: 644 RVA: 0x00010048 File Offset: 0x0000F048
		internal static string ParameterAlreadyDefined
		{
			get
			{
				return Resources.ResourceManager.GetString("ParameterAlreadyDefined", Resources.resourceCulture);
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000285 RID: 645 RVA: 0x0001005E File Offset: 0x0000F05E
		internal static string ParameterCannotBeNegative
		{
			get
			{
				return Resources.ResourceManager.GetString("ParameterCannotBeNegative", Resources.resourceCulture);
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000286 RID: 646 RVA: 0x00010074 File Offset: 0x0000F074
		internal static string ParameterCannotBeNull
		{
			get
			{
				return Resources.ResourceManager.GetString("ParameterCannotBeNull", Resources.resourceCulture);
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0001008A File Offset: 0x0000F08A
		internal static string ParameterIsInvalid
		{
			get
			{
				return Resources.ResourceManager.GetString("ParameterIsInvalid", Resources.resourceCulture);
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000288 RID: 648 RVA: 0x000100A0 File Offset: 0x0000F0A0
		internal static string ParameterMustBeDefined
		{
			get
			{
				return Resources.ResourceManager.GetString("ParameterMustBeDefined", Resources.resourceCulture);
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000289 RID: 649 RVA: 0x000100B6 File Offset: 0x0000F0B6
		internal static string PasswordMustHaveLegalChars
		{
			get
			{
				return Resources.ResourceManager.GetString("PasswordMustHaveLegalChars", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600028A RID: 650 RVA: 0x000100CC File Offset: 0x0000F0CC
		internal static string PerfMonCategoryHelp
		{
			get
			{
				return Resources.ResourceManager.GetString("PerfMonCategoryHelp", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600028B RID: 651 RVA: 0x000100E2 File Offset: 0x0000F0E2
		internal static string PerfMonCategoryName
		{
			get
			{
				return Resources.ResourceManager.GetString("PerfMonCategoryName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600028C RID: 652 RVA: 0x000100F8 File Offset: 0x0000F0F8
		internal static string PerfMonHardProcHelp
		{
			get
			{
				return Resources.ResourceManager.GetString("PerfMonHardProcHelp", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600028D RID: 653 RVA: 0x0001010E File Offset: 0x0000F10E
		internal static string PerfMonHardProcName
		{
			get
			{
				return Resources.ResourceManager.GetString("PerfMonHardProcName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600028E RID: 654 RVA: 0x00010124 File Offset: 0x0000F124
		internal static string PerfMonSoftProcHelp
		{
			get
			{
				return Resources.ResourceManager.GetString("PerfMonSoftProcHelp", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600028F RID: 655 RVA: 0x0001013A File Offset: 0x0000F13A
		internal static string PerfMonSoftProcName
		{
			get
			{
				return Resources.ResourceManager.GetString("PerfMonSoftProcName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000290 RID: 656 RVA: 0x00010150 File Offset: 0x0000F150
		internal static string ProcAndFuncSameName
		{
			get
			{
				return Resources.ResourceManager.GetString("ProcAndFuncSameName", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000291 RID: 657 RVA: 0x00010166 File Offset: 0x0000F166
		internal static string QueryTooLarge
		{
			get
			{
				return Resources.ResourceManager.GetString("QueryTooLarge", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0001017C File Offset: 0x0000F17C
		internal static string ReadFromStreamFailed
		{
			get
			{
				return Resources.ResourceManager.GetString("ReadFromStreamFailed", Resources.resourceCulture);
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000293 RID: 659 RVA: 0x00010192 File Offset: 0x0000F192
		internal static string SocketNoSeek
		{
			get
			{
				return Resources.ResourceManager.GetString("SocketNoSeek", Resources.resourceCulture);
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000294 RID: 660 RVA: 0x000101A8 File Offset: 0x0000F1A8
		internal static string SoftProcQuery
		{
			get
			{
				return Resources.ResourceManager.GetString("SoftProcQuery", Resources.resourceCulture);
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000295 RID: 661 RVA: 0x000101BE File Offset: 0x0000F1BE
		internal static string SPNotSupported
		{
			get
			{
				return Resources.ResourceManager.GetString("SPNotSupported", Resources.resourceCulture);
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000296 RID: 662 RVA: 0x000101D4 File Offset: 0x0000F1D4
		internal static string StreamAlreadyClosed
		{
			get
			{
				return Resources.ResourceManager.GetString("StreamAlreadyClosed", Resources.resourceCulture);
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000297 RID: 663 RVA: 0x000101EA File Offset: 0x0000F1EA
		internal static string StreamNoRead
		{
			get
			{
				return Resources.ResourceManager.GetString("StreamNoRead", Resources.resourceCulture);
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000298 RID: 664 RVA: 0x00010200 File Offset: 0x0000F200
		internal static string StreamNoWrite
		{
			get
			{
				return Resources.ResourceManager.GetString("StreamNoWrite", Resources.resourceCulture);
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000299 RID: 665 RVA: 0x00010216 File Offset: 0x0000F216
		internal static string Timeout
		{
			get
			{
				return Resources.ResourceManager.GetString("Timeout", Resources.resourceCulture);
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600029A RID: 666 RVA: 0x0001022C File Offset: 0x0000F22C
		internal static string TimeoutGettingConnection
		{
			get
			{
				return Resources.ResourceManager.GetString("TimeoutGettingConnection", Resources.resourceCulture);
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600029B RID: 667 RVA: 0x00010242 File Offset: 0x0000F242
		internal static string UnableToConnectToHost
		{
			get
			{
				return Resources.ResourceManager.GetString("UnableToConnectToHost", Resources.resourceCulture);
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600029C RID: 668 RVA: 0x00010258 File Offset: 0x0000F258
		internal static string UnableToExecuteSP
		{
			get
			{
				return Resources.ResourceManager.GetString("UnableToExecuteSP", Resources.resourceCulture);
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600029D RID: 669 RVA: 0x0001026E File Offset: 0x0000F26E
		internal static string UnableToParseFK
		{
			get
			{
				return Resources.ResourceManager.GetString("UnableToParseFK", Resources.resourceCulture);
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600029E RID: 670 RVA: 0x00010284 File Offset: 0x0000F284
		internal static string UnableToRetrieveSProcData
		{
			get
			{
				return Resources.ResourceManager.GetString("UnableToRetrieveSProcData", Resources.resourceCulture);
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600029F RID: 671 RVA: 0x0001029A File Offset: 0x0000F29A
		internal static string UnixSocketsNotSupported
		{
			get
			{
				return Resources.ResourceManager.GetString("UnixSocketsNotSupported", Resources.resourceCulture);
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x000102B0 File Offset: 0x0000F2B0
		internal static string WriteToStreamFailed
		{
			get
			{
				return Resources.ResourceManager.GetString("WriteToStreamFailed", Resources.resourceCulture);
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x000102C6 File Offset: 0x0000F2C6
		internal static string WrongParameterName
		{
			get
			{
				return Resources.ResourceManager.GetString("WrongParameterName", Resources.resourceCulture);
			}
		}

		// Token: 0x040001DA RID: 474
		private const string resName = "MySql.Data.MySqlClient.Properties.Resources";

		// Token: 0x040001DB RID: 475
		private static ResourceManager resourceMan;

		// Token: 0x040001DC RID: 476
		private static CultureInfo resourceCulture;
	}
}
