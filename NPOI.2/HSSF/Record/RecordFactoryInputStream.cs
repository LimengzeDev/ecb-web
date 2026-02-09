using System;
using System.Collections.Generic;
using System.IO;
using NPOI.HSSF.Record.Crypto;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000351 RID: 849
	public class RecordFactoryInputStream
	{
		// Token: 0x06001FCD RID: 8141 RVA: 0x0005C24C File Offset: 0x0005A44C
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

		// Token: 0x06001FCE RID: 8142 RVA: 0x0005C2F8 File Offset: 0x0005A4F8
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

		// Token: 0x06001FCF RID: 8143 RVA: 0x0005C354 File Offset: 0x0005A554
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

		// Token: 0x06001FD0 RID: 8144 RVA: 0x0005C3A0 File Offset: 0x0005A5A0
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
					((DrawingRecord)this._lastRecord).ProcessContinueRecord(continueRecord.Data);
					return null;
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

		// Token: 0x04000F61 RID: 3937
		private RecordInputStream _recStream;

		// Token: 0x04000F62 RID: 3938
		private bool _shouldIncludeContinueRecords;

		// Token: 0x04000F63 RID: 3939
		private Record[] _unreadRecordBuffer;

		// Token: 0x04000F64 RID: 3940
		private int _unreadRecordIndex = -1;

		// Token: 0x04000F65 RID: 3941
		private Record _lastRecord;

		// Token: 0x04000F66 RID: 3942
		private DrawingRecord _lastDrawingRecord = new DrawingRecord();

		// Token: 0x04000F67 RID: 3943
		private int _bofDepth;

		// Token: 0x04000F68 RID: 3944
		private bool _lastRecordWasEOFLevelZero;

		// Token: 0x02000352 RID: 850
		private class StreamEncryptionInfo
		{
			// Token: 0x06001FD1 RID: 8145 RVA: 0x0005C554 File Offset: 0x0005A754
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

			// Token: 0x06001FD2 RID: 8146 RVA: 0x0005C610 File Offset: 0x0005A810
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

			// Token: 0x1700091E RID: 2334
			// (get) Token: 0x06001FD3 RID: 8147 RVA: 0x0005C688 File Offset: 0x0005A888
			public bool HasEncryption
			{
				get
				{
					return this._filePassRec != null;
				}
			}

			// Token: 0x1700091F RID: 2335
			// (get) Token: 0x06001FD4 RID: 8148 RVA: 0x0005C696 File Offset: 0x0005A896
			public Record LastRecord
			{
				get
				{
					return this._lastRecord;
				}
			}

			// Token: 0x17000920 RID: 2336
			// (get) Token: 0x06001FD5 RID: 8149 RVA: 0x0005C69E File Offset: 0x0005A89E
			public bool HasBOFRecord
			{
				get
				{
					return this._hasBOFRecord;
				}
			}

			// Token: 0x04000F69 RID: 3945
			private int _InitialRecordsSize;

			// Token: 0x04000F6A RID: 3946
			private FilePassRecord _filePassRec;

			// Token: 0x04000F6B RID: 3947
			private Record _lastRecord;

			// Token: 0x04000F6C RID: 3948
			private bool _hasBOFRecord;
		}
	}
}
