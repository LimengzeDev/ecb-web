using System;
using System.Collections.Generic;
using System.IO;
using NPOI.HSSF.Record.Chart;
using NPOI.HSSF.Record.Crypto;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002A1 RID: 673
	public class RecordFactoryInputStream
	{
		// Token: 0x0600193A RID: 6458 RVA: 0x00059994 File Offset: 0x00057B94
		public RecordFactoryInputStream(Stream in1, bool shouldIncludeContinueRecords)
		{
			RecordInputStream recordInputStream = new RecordInputStream(in1);
			List<Record> list = new List<Record>();
			RecordFactoryInputStream.StreamEncryptionInfo streamEncryptionInfo = new RecordFactoryInputStream.StreamEncryptionInfo(recordInputStream, list);
			if (streamEncryptionInfo.HasEncryption)
			{
				recordInputStream = streamEncryptionInfo.CreateDecryptingStream(in1);
			}
			if (list.Count != 0)
			{
				this._unreadRecordBuffer = new Record[list.Count];
				this._unreadRecordBuffer = list.ToArray();
				this._unreadRecordIndex = 0;
			}
			this._recStream = recordInputStream;
			this._shouldIncludeContinueRecords = shouldIncludeContinueRecords;
			this._lastRecord = streamEncryptionInfo.LastRecord;
			this._bofDepth = (streamEncryptionInfo.HasBOFRecord ? 1 : 0);
			this._lastRecordWasEOFLevelZero = false;
		}

		// Token: 0x0600193B RID: 6459 RVA: 0x00059A40 File Offset: 0x00057C40
		public Record NextRecord()
		{
			Record record = this.GetNextUnreadRecord();
			if (record != null)
			{
				return record;
			}
			while (this._recStream.HasNextRecord)
			{
				this._recStream.NextRecord();
				if (this._lastRecordWasEOFLevelZero && this._recStream.Sid != 2057)
				{
					return null;
				}
				record = this.ReadNextRecord();
				if (record != null)
				{
					return record;
				}
			}
			return null;
		}

		// Token: 0x0600193C RID: 6460 RVA: 0x00059A9C File Offset: 0x00057C9C
		private Record GetNextUnreadRecord()
		{
			if (this._unreadRecordBuffer != null)
			{
				int unreadRecordIndex = this._unreadRecordIndex;
				if (unreadRecordIndex < this._unreadRecordBuffer.Length)
				{
					Record result = this._unreadRecordBuffer[unreadRecordIndex];
					this._unreadRecordIndex = unreadRecordIndex + 1;
					return result;
				}
				this._unreadRecordIndex = -1;
				this._unreadRecordBuffer = null;
			}
			return null;
		}

		// Token: 0x0600193D RID: 6461 RVA: 0x00059AE8 File Offset: 0x00057CE8
		private Record ReadNextRecord()
		{
			Record record = RecordFactory.CreateSingleRecord(this._recStream);
			this._lastRecordWasEOFLevelZero = false;
			if (record is BOFRecord)
			{
				this._bofDepth++;
				return record;
			}
			if (record is EOFRecord)
			{
				this._bofDepth--;
				if (this._bofDepth < 1)
				{
					this._lastRecordWasEOFLevelZero = true;
				}
				return record;
			}
			if (record is DBCellRecord)
			{
				return null;
			}
			if (record is RKRecord)
			{
				return RecordFactory.ConvertToNumberRecord((RKRecord)record);
			}
			if (record is MulRKRecord)
			{
				Record[] array = RecordFactory.ConvertRKRecords((MulRKRecord)record);
				this._unreadRecordBuffer = array;
				this._unreadRecordIndex = 1;
				return array[0];
			}
			if (record.Sid == 235 && this._lastRecord is DrawingGroupRecord)
			{
				DrawingGroupRecord drawingGroupRecord = (DrawingGroupRecord)this._lastRecord;
				drawingGroupRecord.Join((AbstractEscherHolderRecord)record);
				return null;
			}
			if (record.Sid != 60)
			{
				this._lastRecord = record;
				if (record is DrawingRecord)
				{
					this._lastDrawingRecord = (DrawingRecord)record;
				}
				return record;
			}
			ContinueRecord continueRecord = (ContinueRecord)record;
			if (this._lastRecord is ObjRecord || this._lastRecord is TextObjectRecord)
			{
				this._lastDrawingRecord.ProcessContinueRecord(continueRecord.Data);
				if (this._shouldIncludeContinueRecords)
				{
					return record;
				}
				return null;
			}
			else
			{
				if (this._lastRecord is DrawingGroupRecord)
				{
					((DrawingGroupRecord)this._lastRecord).ProcessContinueRecord(continueRecord.Data);
					return null;
				}
				if (this._lastRecord is DrawingRecord)
				{
					return continueRecord;
				}
				if (this._lastRecord is CrtMlFrtRecord)
				{
					return record;
				}
				if (this._lastRecord is UnknownRecord)
				{
					return record;
				}
				if (this._lastRecord is EOFRecord)
				{
					return record;
				}
				throw new RecordFormatException("Unhandled Continue Record");
			}
		}

		// Token: 0x04000EB1 RID: 3761
		private RecordInputStream _recStream;

		// Token: 0x04000EB2 RID: 3762
		private bool _shouldIncludeContinueRecords;

		// Token: 0x04000EB3 RID: 3763
		private Record[] _unreadRecordBuffer;

		// Token: 0x04000EB4 RID: 3764
		private int _unreadRecordIndex = -1;

		// Token: 0x04000EB5 RID: 3765
		private Record _lastRecord;

		// Token: 0x04000EB6 RID: 3766
		private DrawingRecord _lastDrawingRecord = new DrawingRecord();

		// Token: 0x04000EB7 RID: 3767
		private int _bofDepth;

		// Token: 0x04000EB8 RID: 3768
		private bool _lastRecordWasEOFLevelZero;

		// Token: 0x020002A2 RID: 674
		private class StreamEncryptionInfo
		{
			// Token: 0x0600193E RID: 6462 RVA: 0x00059C94 File Offset: 0x00057E94
			public StreamEncryptionInfo(RecordInputStream rs, List<Record> outputRecs)
			{
				rs.NextRecord();
				int num = 4 + rs.Remaining;
				Record record = RecordFactory.CreateSingleRecord(rs);
				outputRecs.Add(record);
				FilePassRecord filePassRec = null;
				if (record is BOFRecord)
				{
					this._hasBOFRecord = true;
					if (rs.HasNextRecord)
					{
						rs.NextRecord();
						record = RecordFactory.CreateSingleRecord(rs);
						num += record.RecordSize;
						outputRecs.Add(record);
						if (record is WriteProtectRecord && rs.HasNextRecord)
						{
							rs.NextRecord();
							record = RecordFactory.CreateSingleRecord(rs);
							num += record.RecordSize;
							outputRecs.Add(record);
						}
						if (record is FilePassRecord)
						{
							filePassRec = (FilePassRecord)record;
							outputRecs.RemoveAt(outputRecs.Count - 1);
							record = outputRecs[0];
						}
						else if (record is EOFRecord)
						{
							throw new InvalidOperationException("Nothing between BOF and EOF");
						}
					}
				}
				else
				{
					this._hasBOFRecord = false;
				}
				this._InitialRecordsSize = num;
				this._filePassRec = filePassRec;
				this._lastRecord = record;
			}

			// Token: 0x0600193F RID: 6463 RVA: 0x00059D84 File Offset: 0x00057F84
			public RecordInputStream CreateDecryptingStream(Stream original)
			{
				FilePassRecord filePassRec = this._filePassRec;
				string currentUserPassword = Biff8EncryptionKey.CurrentUserPassword;
				Biff8EncryptionKey biff8EncryptionKey;
				if (currentUserPassword == null)
				{
					biff8EncryptionKey = Biff8EncryptionKey.Create(filePassRec.DocId);
				}
				else
				{
					biff8EncryptionKey = Biff8EncryptionKey.Create(currentUserPassword, filePassRec.DocId);
				}
				if (!biff8EncryptionKey.Validate(filePassRec.SaltData, filePassRec.SaltHash))
				{
					throw new EncryptedDocumentException(((currentUserPassword == null) ? "Default" : "Supplied") + " password is invalid for docId/saltData/saltHash");
				}
				return new RecordInputStream(original, biff8EncryptionKey, this._InitialRecordsSize);
			}

			// Token: 0x17000746 RID: 1862
			// (get) Token: 0x06001940 RID: 6464 RVA: 0x00059DFC File Offset: 0x00057FFC
			public bool HasEncryption
			{
				get
				{
					return this._filePassRec != null;
				}
			}

			// Token: 0x17000747 RID: 1863
			// (get) Token: 0x06001941 RID: 6465 RVA: 0x00059E0A File Offset: 0x0005800A
			public Record LastRecord
			{
				get
				{
					return this._lastRecord;
				}
			}

			// Token: 0x17000748 RID: 1864
			// (get) Token: 0x06001942 RID: 6466 RVA: 0x00059E12 File Offset: 0x00058012
			public bool HasBOFRecord
			{
				get
				{
					return this._hasBOFRecord;
				}
			}

			// Token: 0x04000EB9 RID: 3769
			private int _InitialRecordsSize;

			// Token: 0x04000EBA RID: 3770
			private FilePassRecord _filePassRec;

			// Token: 0x04000EBB RID: 3771
			private Record _lastRecord;

			// Token: 0x04000EBC RID: 3772
			private bool _hasBOFRecord;
		}
	}
}
