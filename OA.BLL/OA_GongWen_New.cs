using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x0200001B RID: 27
	public class OA_GongWen_New
	{
		// Token: 0x06000139 RID: 313 RVA: 0x00013AC4 File Offset: 0x00011CC4
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_GongWen_New");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00013B24 File Offset: 0x00011D24
		public bool Add(OA_GongWen_New model, List<OA_GongWen_View_Record> viewers, List<OA_GongWen_Files_New> files)
		{
			int num = 0;
			new OA_GongWen_Files_New();
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				sqlCommand.Transaction = sqlTransaction;
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Clear();
					stringBuilder.Append("insert into OA_GongWen_New(");
					stringBuilder.Append("Id,ColumnId,ColumnPath,Title,GongWenNo,ReciveTitle,ReciveNo,ReciveUnit,ServiceUnit,Range,Proofing,Num,GongWenConent,InsidenCode,IssuedCode,Creator,CreateTime,DeliveryTime,Issued,LevelIssued,LevelInside)");
					stringBuilder.Append(" values (");
					stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@Title,@GongWenNo,@ReciveTitle,@ReciveNo,@ReciveUnit,@ServiceUnit,@Range,@Proofing,@Num,@GongWenConent,@InsidenCode,@IssuedCode,@Creator,@CreateTime,@DeliveryTime,@Issued,@LevelIssued,@LevelInside)");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
						new SqlParameter("@Title", SqlDbType.NVarChar, 200),
						new SqlParameter("@GongWenNo", SqlDbType.NVarChar, 150),
						new SqlParameter("@ReciveTitle", SqlDbType.NVarChar, 200),
						new SqlParameter("@ReciveNo", SqlDbType.NVarChar, 150),
						new SqlParameter("@ReciveUnit", SqlDbType.NVarChar, 150),
						new SqlParameter("@ServiceUnit", SqlDbType.NVarChar, 150),
						new SqlParameter("@Range", SqlDbType.NVarChar, 150),
						new SqlParameter("@Proofing", SqlDbType.NVarChar, 150),
						new SqlParameter("@Num", SqlDbType.NVarChar, 150),
						new SqlParameter("@GongWenConent", SqlDbType.NVarChar, -1),
						new SqlParameter("@InsidenCode", SqlDbType.NVarChar, 1),
						new SqlParameter("@IssuedCode", SqlDbType.NChar, 1),
						new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@CreateTime", SqlDbType.DateTime),
						new SqlParameter("@DeliveryTime", SqlDbType.DateTime),
						new SqlParameter("@Issued", SqlDbType.Bit, 1),
						new SqlParameter("@LevelIssued", SqlDbType.Int, 4),
						new SqlParameter("@LevelInside", SqlDbType.Int, 4)
					};
					array[0].Value = (model.Id = Guid.NewGuid());
					array[1].Value = model.ColumnId;
					array[2].Value = model.ColumnPath;
					array[3].Value = model.Title;
					array[4].Value = model.GongWenNo;
					array[5].Value = model.ReciveTitle;
					array[6].Value = model.ReciveNo;
					array[7].Value = model.ReciveUnit;
					array[8].Value = model.ServiceUnit;
					array[9].Value = model.Range;
					array[10].Value = model.Proofing;
					array[11].Value = model.Num;
					array[12].Value = model.GongWenConent;
					array[13].Value = model.InsidenCode;
					array[14].Value = model.IssuedCode;
					array[15].Value = model.Creator;
					array[16].Value = model.CreateTime;
					array[17].Value = model.DeliveryTime;
					array[18].Value = model.Issued;
					array[19].Value = model.LevelIssued;
					array[20].Value = model.LevelInside;
					OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0)
					{
						if (viewers.Count > 0)
						{
							foreach (OA_GongWen_View_Record oa_GongWen_View_Record in viewers)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_View_Record(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,Viewer,ViewerType,Mark,CheckResult,UpdateTime,CreatTime,Creator,IsOver,IsRead,LevelIssued,LevelInside)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@Viewer,@ViewerType,@Mark,@CheckResult,@UpdateTime,@CreatTime,@Creator,@IsOver,@IsRead,@LevelIssued,@LevelInside)");
								SqlParameter[] array2 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1),
									new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
									new SqlParameter("@CheckResult", SqlDbType.Int, 4),
									new SqlParameter("@UpdateTime", SqlDbType.DateTime),
									new SqlParameter("@CreatTime", SqlDbType.DateTime),
									new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@IsOver", SqlDbType.Int, 4),
									new SqlParameter("@IsRead", SqlDbType.Int, 4),
									new SqlParameter("LevelIssued", SqlDbType.Int, 4),
									new SqlParameter("LevelInside", SqlDbType.Int, 4)
								};
								array2[0].Value = (oa_GongWen_View_Record.Id = Guid.NewGuid());
								array2[1].Value = model.ColumnId;
								array2[2].Value = model.ColumnPath;
								array2[3].Value = model.Id;
								array2[4].Value = oa_GongWen_View_Record.Viewer;
								array2[5].Value = oa_GongWen_View_Record.ViewerType;
								array2[6].Value = oa_GongWen_View_Record.Mark;
								array2[7].Value = oa_GongWen_View_Record.CheckResult;
								array2[8].Value = oa_GongWen_View_Record.UpdateTime;
								array2[9].Value = model.CreateTime;
								array2[10].Value = model.Creator;
								array2[11].Value = oa_GongWen_View_Record.IsOver;
								array2[12].Value = oa_GongWen_View_Record.IsRead;
								array2[13].Value = model.LevelIssued;
								array2[14].Value = model.LevelInside;
								OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
						if (files.Count > 0)
						{
							foreach (OA_GongWen_Files_New oa_GongWen_Files_New in files)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_Files_New(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,TypeCode,CreateTime,CreateUser)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@FileName,@FilePath,@TypeCode,@CreateTime,@CreateUser)");
								SqlParameter[] array3 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@FileName", SqlDbType.NVarChar, 200),
									new SqlParameter("@FilePath", SqlDbType.NVarChar, 500),
									new SqlParameter("@TypeCode", SqlDbType.NVarChar, 1),
									new SqlParameter("@CreateTime", SqlDbType.DateTime),
									new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16)
								};
								array3[0].Value = (oa_GongWen_Files_New.Id = Guid.NewGuid());
								array3[1].Value = model.ColumnId;
								array3[2].Value = model.ColumnPath;
								array3[3].Value = model.Id;
								array3[4].Value = oa_GongWen_Files_New.FileName;
								array3[5].Value = oa_GongWen_Files_New.FilePath;
								array3[6].Value = oa_GongWen_Files_New.TypeCode;
								array3[7].Value = model.CreateTime;
								array3[8].Value = model.Creator;
								OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
					}
					sqlTransaction.Commit();
				}
				catch (SqlException ex)
				{
					num = 0;
					sqlTransaction.Rollback();
					throw new Exception(ex.Message);
				}
				finally
				{
					sqlCommand.Dispose();
					sqlConnection.Close();
				}
			}
			return num > 0;
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00014490 File Offset: 0x00012690
		public bool Update(OA_GongWen_New model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_GongWen_New set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Title=@Title,");
			stringBuilder.Append("GongWenNo=@GongWenNo,");
			stringBuilder.Append("ReciveTitle=@ReciveTitle,");
			stringBuilder.Append("ReciveNo=@ReciveNo,");
			stringBuilder.Append("ReciveUnit=@ReciveUnit,");
			stringBuilder.Append("ServiceUnit=@ServiceUnit,");
			stringBuilder.Append("Range=@Range,");
			stringBuilder.Append("Proofing=@Proofing,");
			stringBuilder.Append("Num=@Num,");
			stringBuilder.Append("GongWenConent=@GongWenConent,");
			stringBuilder.Append("InsidenCode=@InsidenCode,");
			stringBuilder.Append("IssuedCode=@IssuedCode,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("DeliveryTime=@DeliveryTime,");
			stringBuilder.Append("Issued=@Issued,");
			stringBuilder.Append("LevelIssued=@LevelIssued,");
			stringBuilder.Append("LevelInside=@LevelInside");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Title", SqlDbType.NVarChar, 200),
				new SqlParameter("@GongWenNo", SqlDbType.NVarChar, 150),
				new SqlParameter("@ReciveTitle", SqlDbType.NVarChar, 200),
				new SqlParameter("@ReciveNo", SqlDbType.NVarChar, 150),
				new SqlParameter("@ReciveUnit", SqlDbType.NVarChar, 150),
				new SqlParameter("@ServiceUnit", SqlDbType.NVarChar, 150),
				new SqlParameter("@Range", SqlDbType.NVarChar, 150),
				new SqlParameter("@Proofing", SqlDbType.NVarChar, 150),
				new SqlParameter("@Num", SqlDbType.NVarChar, 150),
				new SqlParameter("@GongWenConent", SqlDbType.NVarChar, -1),
				new SqlParameter("@InsidenCode", SqlDbType.NVarChar, 1),
				new SqlParameter("@IssuedCode", SqlDbType.NChar, 1),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@DeliveryTime", SqlDbType.DateTime),
				new SqlParameter("@Issued", SqlDbType.Bit, 1),
				new SqlParameter("@LevelIssued", SqlDbType.Int, 4),
				new SqlParameter("@LevelInside", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Title;
			array[3].Value = model.GongWenNo;
			array[4].Value = model.ReciveTitle;
			array[5].Value = model.ReciveNo;
			array[6].Value = model.ReciveUnit;
			array[7].Value = model.ServiceUnit;
			array[8].Value = model.Range;
			array[9].Value = model.Proofing;
			array[10].Value = model.Num;
			array[11].Value = model.GongWenConent;
			array[12].Value = model.InsidenCode;
			array[13].Value = model.IssuedCode;
			array[14].Value = model.Creator;
			array[15].Value = model.CreateTime;
			array[16].Value = model.DeliveryTime;
			array[17].Value = model.Issued;
			array[18].Value = model.LevelIssued;
			array[19].Value = model.LevelInside;
			array[20].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000148C4 File Offset: 0x00012AC4
		public bool UpdateGongWen(OA_GongWen_New model, List<OA_GongWen_View_Record> viewers, List<OA_GongWen_Files_New> files, bool moveNext = false)
		{
			int num = 0;
			OA_GongWen_Files_New oa_GongWen_Files_New = new OA_GongWen_Files_New();
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				sqlCommand.Transaction = sqlTransaction;
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Clear();
					stringBuilder.Append("update OA_GongWen_New set ");
					stringBuilder.Append("ColumnId=@ColumnId,");
					stringBuilder.Append("ColumnPath=@ColumnPath,");
					stringBuilder.Append("Title=@Title,");
					stringBuilder.Append("GongWenNo=@GongWenNo,");
					stringBuilder.Append("ReciveTitle=@ReciveTitle,");
					stringBuilder.Append("ReciveNo=@ReciveNo,");
					stringBuilder.Append("ReciveUnit=@ReciveUnit,");
					stringBuilder.Append("ServiceUnit=@ServiceUnit,");
					stringBuilder.Append("Range=@Range,");
					stringBuilder.Append("Proofing=@Proofing,");
					stringBuilder.Append("Num=@Num,");
					stringBuilder.Append("GongWenConent=@GongWenConent,");
					stringBuilder.Append("InsidenCode=@InsidenCode,");
					stringBuilder.Append("IssuedCode=@IssuedCode,");
					stringBuilder.Append("Creator=@Creator,");
					stringBuilder.Append("CreateTime=@CreateTime,");
					stringBuilder.Append("DeliveryTime=@DeliveryTime,");
					stringBuilder.Append("Issued=@Issued,");
					stringBuilder.Append("LevelIssued=@LevelIssued,");
					stringBuilder.Append("LevelInside=@LevelInside");
					stringBuilder.Append(" where Id=@Id ");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
						new SqlParameter("@Title", SqlDbType.NVarChar, 200),
						new SqlParameter("@GongWenNo", SqlDbType.NVarChar, 150),
						new SqlParameter("@ReciveTitle", SqlDbType.NVarChar, 200),
						new SqlParameter("@ReciveNo", SqlDbType.NVarChar, 150),
						new SqlParameter("@ReciveUnit", SqlDbType.NVarChar, 150),
						new SqlParameter("@ServiceUnit", SqlDbType.NVarChar, 150),
						new SqlParameter("@Range", SqlDbType.NVarChar, 150),
						new SqlParameter("@Proofing", SqlDbType.NVarChar, 150),
						new SqlParameter("@Num", SqlDbType.NVarChar, 150),
						new SqlParameter("@GongWenConent", SqlDbType.NVarChar, -1),
						new SqlParameter("@InsidenCode", SqlDbType.NVarChar, 1),
						new SqlParameter("@IssuedCode", SqlDbType.NChar, 1),
						new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@CreateTime", SqlDbType.DateTime),
						new SqlParameter("@DeliveryTime", SqlDbType.DateTime),
						new SqlParameter("@Issued", SqlDbType.Bit, 1),
						new SqlParameter("@LevelIssued", SqlDbType.Int, 4),
						new SqlParameter("@LevelInside", SqlDbType.Int, 4),
						new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
					};
					array[0].Value = model.ColumnId;
					array[1].Value = model.ColumnPath;
					array[2].Value = model.Title;
					array[3].Value = model.GongWenNo;
					array[4].Value = model.ReciveTitle;
					array[5].Value = model.ReciveNo;
					array[6].Value = model.ReciveUnit;
					array[7].Value = model.ServiceUnit;
					array[8].Value = model.Range;
					array[9].Value = model.Proofing;
					array[10].Value = model.Num;
					array[11].Value = model.GongWenConent;
					array[12].Value = model.InsidenCode;
					array[13].Value = model.IssuedCode;
					array[14].Value = model.Creator;
					array[15].Value = model.CreateTime;
					array[16].Value = model.DeliveryTime;
					array[17].Value = model.Issued;
					array[18].Value = model.LevelIssued;
					array[19].Value = model.LevelInside;
					array[20].Value = model.Id;
					OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0)
					{
						if (viewers.Count > 0)
						{
							if (!moveNext)
							{
								stringBuilder.Clear();
								stringBuilder.Append("delete from OA_GongWen_View_Record where GongWenId=@GongWenId and LevelInside=@LevelInside");
								SqlParameter[] array2 = new SqlParameter[]
								{
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@LevelInside", SqlDbType.Int)
								};
								array2[0].Value = model.Id;
								array2[1].Value = model.LevelInside;
								OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
								num = sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
							foreach (OA_GongWen_View_Record oa_GongWen_View_Record in viewers)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_View_Record(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,Viewer,ViewerType,Mark,CheckResult,UpdateTime,CreatTime,Creator,IsOver,IsRead,LevelIssued,LevelInside)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@Viewer,@ViewerType,@Mark,@CheckResult,@UpdateTime,@CreatTime,@Creator,@IsOver,@IsRead,@LevelIssued,@LevelInside)");
								SqlParameter[] array3 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1),
									new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
									new SqlParameter("@CheckResult", SqlDbType.Int, 4),
									new SqlParameter("@UpdateTime", SqlDbType.DateTime),
									new SqlParameter("@CreatTime", SqlDbType.DateTime),
									new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@IsOver", SqlDbType.Int, 4),
									new SqlParameter("@IsRead", SqlDbType.Int, 4),
									new SqlParameter("LevelIssued", SqlDbType.Int, 4),
									new SqlParameter("LevelInside", SqlDbType.Int, 4)
								};
								array3[0].Value = (oa_GongWen_View_Record.Id = Guid.NewGuid());
								array3[1].Value = model.ColumnId;
								array3[2].Value = model.ColumnPath;
								array3[3].Value = model.Id;
								array3[4].Value = oa_GongWen_View_Record.Viewer;
								array3[5].Value = oa_GongWen_View_Record.ViewerType;
								array3[6].Value = oa_GongWen_View_Record.Mark;
								array3[7].Value = oa_GongWen_View_Record.CheckResult;
								array3[8].Value = oa_GongWen_View_Record.UpdateTime;
								array3[9].Value = model.CreateTime;
								array3[10].Value = model.Creator;
								array3[11].Value = oa_GongWen_View_Record.IsOver;
								array3[12].Value = oa_GongWen_View_Record.IsRead;
								array3[13].Value = model.LevelIssued;
								array3[14].Value = model.LevelInside;
								OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
						new List<OA_GongWen_Files_New>();
						stringBuilder.Clear();
						stringBuilder.Append("select Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,TypeCode,CreateTime,CreateUser from OA_GongWen_Files_New ");
						stringBuilder.Append(" where GongWenId=@GongWenId and TypeCode=" + 1.ToString());
						SqlParameter[] array4 = new SqlParameter[]
						{
							new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16)
						};
						array4[0].Value = model.Id;
						OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array4);
						SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
						DataSet dataSet = new DataSet();
						sqlDataAdapter.Fill(dataSet, "ds");
						sqlCommand.Parameters.Clear();
						if (dataSet.Tables[0].Rows.Count > 0)
						{
							List<string> list = new List<string>();
							foreach (object obj in dataSet.Tables[0].Rows)
							{
								DataRow row = (DataRow)obj;
								OA_GongWen_Files_New model_file = oa_GongWen_Files_New.DataRowToModel(row);
								OA_GongWen_Files_New oa_GongWen_Files_New2 = files.Find((OA_GongWen_Files_New r) => r.FilePath == model_file.FilePath);
								if (oa_GongWen_Files_New2 != null)
								{
									list.Add("'" + model_file.Id + "'");
									files.Remove(oa_GongWen_Files_New2);
								}
							}
							stringBuilder.Clear();
							stringBuilder.Append("delete from OA_GongWen_Files_New ");
							stringBuilder.Append(string.Concat(new object[]
							{
								" where GongWenId='",
								model.Id,
								"' and TypeCode=",
								1.ToString()
							}));
							if (list.Count > 0)
							{
								stringBuilder.Append(" and Id not in (" + string.Join(",", list) + ")");
							}
							OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), null);
							sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
						}
						if (files.Count > 0)
						{
							foreach (OA_GongWen_Files_New oa_GongWen_Files_New3 in files)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_Files_New(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,TypeCode,CreateTime,CreateUser)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@FileName,@FilePath,@TypeCode,@CreateTime,@CreateUser)");
								SqlParameter[] array5 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@FileName", SqlDbType.NVarChar, 200),
									new SqlParameter("@FilePath", SqlDbType.NVarChar, 500),
									new SqlParameter("@TypeCode", SqlDbType.NVarChar, 1),
									new SqlParameter("@CreateTime", SqlDbType.DateTime),
									new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16)
								};
								array5[0].Value = (oa_GongWen_Files_New3.Id = Guid.NewGuid());
								array5[1].Value = model.ColumnId;
								array5[2].Value = model.ColumnPath;
								array5[3].Value = model.Id;
								array5[4].Value = oa_GongWen_Files_New3.FileName;
								array5[5].Value = oa_GongWen_Files_New3.FilePath;
								array5[6].Value = oa_GongWen_Files_New3.TypeCode;
								array5[7].Value = model.CreateTime;
								array5[8].Value = model.Creator;
								OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array5);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
					}
					sqlTransaction.Commit();
				}
				catch (SqlException ex)
				{
					num = 0;
					sqlTransaction.Rollback();
					throw new Exception(ex.Message);
				}
				finally
				{
					sqlCommand.Dispose();
					sqlConnection.Close();
				}
			}
			return num > 0;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000155D8 File Offset: 0x000137D8
		public bool AddIssued(OA_GongWen_New model, List<OA_GongWen_View_Record> viewers, List<OA_GongWen_Files_New> files)
		{
			int num = 0;
			new OA_GongWen_Files_New();
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				sqlCommand.Transaction = sqlTransaction;
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Clear();
					stringBuilder.Append("insert into OA_GongWen_New(");
					stringBuilder.Append("Id,ColumnId,ColumnPath,Title,GongWenNo,ReciveTitle,ReciveNo,ReciveUnit,ServiceUnit,Range,Proofing,Num,GongWenConent,InsidenCode,IssuedCode,Creator,CreateTime,DeliveryTime,Issued,LevelIssued,LevelInside)");
					stringBuilder.Append(" values (");
					stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@Title,@GongWenNo,@ReciveTitle,@ReciveNo,@ReciveUnit,@ServiceUnit,@Range,@Proofing,@Num,@GongWenConent,@InsidenCode,@IssuedCode,@Creator,@CreateTime,@DeliveryTime,@Issued,@LevelIssued,@LevelInside)");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
						new SqlParameter("@Title", SqlDbType.NVarChar, 200),
						new SqlParameter("@GongWenNo", SqlDbType.NVarChar, 150),
						new SqlParameter("@ReciveTitle", SqlDbType.NVarChar, 200),
						new SqlParameter("@ReciveNo", SqlDbType.NVarChar, 150),
						new SqlParameter("@ReciveUnit", SqlDbType.NVarChar, 150),
						new SqlParameter("@ServiceUnit", SqlDbType.NVarChar, 150),
						new SqlParameter("@Range", SqlDbType.NVarChar, 150),
						new SqlParameter("@Proofing", SqlDbType.NVarChar, 150),
						new SqlParameter("@Num", SqlDbType.NVarChar, 150),
						new SqlParameter("@GongWenConent", SqlDbType.NVarChar, -1),
						new SqlParameter("@InsidenCode", SqlDbType.NVarChar, 1),
						new SqlParameter("@IssuedCode", SqlDbType.NChar, 1),
						new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@CreateTime", SqlDbType.DateTime),
						new SqlParameter("@DeliveryTime", SqlDbType.DateTime),
						new SqlParameter("@Issued", SqlDbType.Bit, 1),
						new SqlParameter("@LevelIssued", SqlDbType.Int, 4),
						new SqlParameter("@LevelInside", SqlDbType.Int, 4)
					};
					array[0].Value = (model.Id = Guid.NewGuid());
					array[1].Value = model.ColumnId;
					array[2].Value = model.ColumnPath;
					array[3].Value = model.Title;
					array[4].Value = model.GongWenNo;
					array[5].Value = model.ReciveTitle;
					array[6].Value = model.ReciveNo;
					array[7].Value = model.ReciveUnit;
					array[8].Value = model.ServiceUnit;
					array[9].Value = model.Range;
					array[10].Value = model.Proofing;
					array[11].Value = model.Num;
					array[12].Value = model.GongWenConent;
					array[13].Value = model.InsidenCode;
					array[14].Value = model.IssuedCode;
					array[15].Value = model.Creator;
					array[16].Value = model.CreateTime;
					array[17].Value = model.DeliveryTime;
					array[18].Value = model.Issued;
					array[19].Value = model.LevelIssued;
					array[20].Value = model.LevelInside;
					OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0)
					{
						if (viewers.Count > 0)
						{
							foreach (OA_GongWen_View_Record oa_GongWen_View_Record in viewers)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_View_Record(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,Viewer,ViewerType,Mark,CheckResult,UpdateTime,CreatTime,Creator,IsOver,IsRead,LevelIssued,LevelInside)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@Viewer,@ViewerType,@Mark,@CheckResult,@UpdateTime,@CreatTime,@Creator,@IsOver,@IsRead,@LevelIssued,@LevelInside)");
								SqlParameter[] array2 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1),
									new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
									new SqlParameter("@CheckResult", SqlDbType.Int, 4),
									new SqlParameter("@UpdateTime", SqlDbType.DateTime),
									new SqlParameter("@CreatTime", SqlDbType.DateTime),
									new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@IsOver", SqlDbType.Int, 4),
									new SqlParameter("@IsRead", SqlDbType.Int, 4),
									new SqlParameter("LevelIssued", SqlDbType.Int, 4),
									new SqlParameter("LevelInside", SqlDbType.Int, 4)
								};
								array2[0].Value = (oa_GongWen_View_Record.Id = Guid.NewGuid());
								array2[1].Value = model.ColumnId;
								array2[2].Value = model.ColumnPath;
								array2[3].Value = model.Id;
								array2[4].Value = oa_GongWen_View_Record.Viewer;
								array2[5].Value = oa_GongWen_View_Record.ViewerType;
								array2[6].Value = oa_GongWen_View_Record.Mark;
								array2[7].Value = oa_GongWen_View_Record.CheckResult;
								array2[8].Value = oa_GongWen_View_Record.UpdateTime;
								array2[9].Value = oa_GongWen_View_Record.CreatTime;
								array2[10].Value = oa_GongWen_View_Record.Creator;
								array2[11].Value = oa_GongWen_View_Record.IsOver;
								array2[12].Value = oa_GongWen_View_Record.IsRead;
								array2[13].Value = oa_GongWen_View_Record.LevelIssued;
								array2[14].Value = 0;
								OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
						if (files.Count > 0)
						{
							foreach (OA_GongWen_Files_New oa_GongWen_Files_New in files)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_Files_New(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,TypeCode,CreateTime,CreateUser)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@FileName,@FilePath,@TypeCode,@CreateTime,@CreateUser)");
								SqlParameter[] array3 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@FileName", SqlDbType.NVarChar, 200),
									new SqlParameter("@FilePath", SqlDbType.NVarChar, 500),
									new SqlParameter("@TypeCode", SqlDbType.NVarChar, 1),
									new SqlParameter("@CreateTime", SqlDbType.DateTime),
									new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16)
								};
								array3[0].Value = (oa_GongWen_Files_New.Id = Guid.NewGuid());
								array3[1].Value = model.ColumnId;
								array3[2].Value = model.ColumnPath;
								array3[3].Value = model.Id;
								array3[4].Value = oa_GongWen_Files_New.FileName;
								array3[5].Value = oa_GongWen_Files_New.FilePath;
								array3[6].Value = oa_GongWen_Files_New.TypeCode;
								array3[7].Value = model.CreateTime;
								array3[8].Value = model.Creator;
								OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
					}
					sqlTransaction.Commit();
				}
				catch (SqlException ex)
				{
					num = 0;
					sqlTransaction.Rollback();
					throw new Exception(ex.Message);
				}
				finally
				{
					sqlCommand.Dispose();
					sqlConnection.Close();
				}
			}
			return num > 0;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00015F60 File Offset: 0x00014160
		public bool UpdateIssideGongWen(OA_GongWen_New model, OA_GongWen_View_Record updateViewers, List<OA_GongWen_View_Record> viewers, List<OA_GongWen_Files_New> files, bool IsCheck)
		{
			int num = 0;
			OA_GongWen_Files_New oa_GongWen_Files_New = new OA_GongWen_Files_New();
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				sqlCommand.Transaction = sqlTransaction;
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Clear();
					stringBuilder.Append("update OA_GongWen_New set ");
					stringBuilder.Append("ColumnId=@ColumnId,");
					stringBuilder.Append("ColumnPath=@ColumnPath,");
					stringBuilder.Append("Title=@Title,");
					stringBuilder.Append("GongWenNo=@GongWenNo,");
					stringBuilder.Append("ReciveTitle=@ReciveTitle,");
					stringBuilder.Append("ReciveNo=@ReciveNo,");
					stringBuilder.Append("ReciveUnit=@ReciveUnit,");
					stringBuilder.Append("ServiceUnit=@ServiceUnit,");
					stringBuilder.Append("Range=@Range,");
					stringBuilder.Append("Proofing=@Proofing,");
					stringBuilder.Append("Num=@Num,");
					stringBuilder.Append("GongWenConent=@GongWenConent,");
					stringBuilder.Append("InsidenCode=@InsidenCode,");
					stringBuilder.Append("IssuedCode=@IssuedCode,");
					stringBuilder.Append("Creator=@Creator,");
					stringBuilder.Append("CreateTime=@CreateTime,");
					stringBuilder.Append("DeliveryTime=@DeliveryTime,");
					stringBuilder.Append("Issued=@Issued,");
					stringBuilder.Append("LevelIssued=@LevelIssued,");
					stringBuilder.Append("LevelInside=@LevelInside");
					stringBuilder.Append(" where Id=@Id ");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
						new SqlParameter("@Title", SqlDbType.NVarChar, 200),
						new SqlParameter("@GongWenNo", SqlDbType.NVarChar, 150),
						new SqlParameter("@ReciveTitle", SqlDbType.NVarChar, 200),
						new SqlParameter("@ReciveNo", SqlDbType.NVarChar, 150),
						new SqlParameter("@ReciveUnit", SqlDbType.NVarChar, 150),
						new SqlParameter("@ServiceUnit", SqlDbType.NVarChar, 150),
						new SqlParameter("@Range", SqlDbType.NVarChar, 150),
						new SqlParameter("@Proofing", SqlDbType.NVarChar, 150),
						new SqlParameter("@Num", SqlDbType.NVarChar, 150),
						new SqlParameter("@GongWenConent", SqlDbType.NVarChar, -1),
						new SqlParameter("@InsidenCode", SqlDbType.NVarChar, 1),
						new SqlParameter("@IssuedCode", SqlDbType.NChar, 1),
						new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@CreateTime", SqlDbType.DateTime),
						new SqlParameter("@DeliveryTime", SqlDbType.DateTime),
						new SqlParameter("@Issued", SqlDbType.Bit, 1),
						new SqlParameter("@LevelIssued", SqlDbType.Int, 4),
						new SqlParameter("@LevelInside", SqlDbType.Int, 4),
						new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
					};
					array[0].Value = model.ColumnId;
					array[1].Value = model.ColumnPath;
					array[2].Value = model.Title;
					array[3].Value = model.GongWenNo;
					array[4].Value = model.ReciveTitle;
					array[5].Value = model.ReciveNo;
					array[6].Value = model.ReciveUnit;
					array[7].Value = model.ServiceUnit;
					array[8].Value = model.Range;
					array[9].Value = model.Proofing;
					array[10].Value = model.Num;
					array[11].Value = model.GongWenConent;
					array[12].Value = model.InsidenCode;
					array[13].Value = model.IssuedCode;
					array[14].Value = model.Creator;
					array[15].Value = model.CreateTime;
					array[16].Value = model.DeliveryTime;
					array[17].Value = model.Issued;
					array[18].Value = model.LevelIssued;
					array[19].Value = model.LevelInside;
					array[20].Value = model.Id;
					OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0)
					{
						if (updateViewers != null)
						{
							stringBuilder.Clear();
							stringBuilder.Append("update OA_GongWen_View_Record set ");
							stringBuilder.Append("ColumnId=@ColumnId,");
							stringBuilder.Append("ColumnPath=@ColumnPath,");
							stringBuilder.Append("GongWenId=@GongWenId,");
							stringBuilder.Append("Viewer=@Viewer,");
							stringBuilder.Append("ViewerType=@ViewerType,");
							stringBuilder.Append("Mark=@Mark,");
							stringBuilder.Append("CheckResult=@CheckResult,");
							stringBuilder.Append("UpdateTime=@UpdateTime,");
							stringBuilder.Append("CreatTime=@CreatTime,");
							stringBuilder.Append("Creator=@Creator,");
							stringBuilder.Append("IsOver=@IsOver,");
							stringBuilder.Append("IsRead=@IsRead,");
							stringBuilder.Append("LevelIssued=@LevelIssued,");
							stringBuilder.Append("LevelInside=@LevelInside");
							stringBuilder.Append(" where Id=@Id ");
							SqlParameter[] array2 = new SqlParameter[]
							{
								new SqlParameter("@ColumnId", SqlDbType.Int, 4),
								new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
								new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
								new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
								new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1),
								new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
								new SqlParameter("@CheckResult", SqlDbType.Int, 4),
								new SqlParameter("@UpdateTime", SqlDbType.DateTime),
								new SqlParameter("@CreatTime", SqlDbType.DateTime),
								new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
								new SqlParameter("@IsOver", SqlDbType.Int, 4),
								new SqlParameter("@IsRead", SqlDbType.Int, 4),
								new SqlParameter("LevelIssued", SqlDbType.Int, 4),
								new SqlParameter("LevelInside", SqlDbType.Int, 4),
								new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
							};
							array2[0].Value = updateViewers.ColumnId;
							array2[1].Value = updateViewers.ColumnPath;
							array2[2].Value = updateViewers.GongWenId;
							array2[3].Value = updateViewers.Viewer;
							array2[4].Value = updateViewers.ViewerType;
							array2[5].Value = updateViewers.Mark;
							array2[6].Value = updateViewers.CheckResult;
							array2[7].Value = updateViewers.UpdateTime;
							array2[8].Value = updateViewers.CreatTime;
							array2[9].Value = updateViewers.Creator;
							array2[10].Value = updateViewers.IsOver;
							array2[11].Value = updateViewers.IsRead;
							array2[12].Value = updateViewers.LevelIssued;
							array2[13].Value = updateViewers.LevelInside;
							array2[14].Value = updateViewers.Id;
							OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
							sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
						}
						if (num > 0 && viewers.Count > 0)
						{
							foreach (OA_GongWen_View_Record oa_GongWen_View_Record in viewers)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_View_Record(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,Viewer,ViewerType,Mark,CheckResult,UpdateTime,CreatTime,Creator,IsOver,IsRead,LevelIssued,LevelInside)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@Viewer,@ViewerType,@Mark,@CheckResult,@UpdateTime,@CreatTime,@Creator,@IsOver,@IsRead,@LevelIssued,@LevelInside)");
								SqlParameter[] array3 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1),
									new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
									new SqlParameter("@CheckResult", SqlDbType.Int, 4),
									new SqlParameter("@UpdateTime", SqlDbType.DateTime),
									new SqlParameter("@CreatTime", SqlDbType.DateTime),
									new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@IsOver", SqlDbType.Int, 4),
									new SqlParameter("@IsRead", SqlDbType.Int, 4),
									new SqlParameter("LevelIssued", SqlDbType.Int, 4),
									new SqlParameter("LevelInside", SqlDbType.Int, 4)
								};
								array3[0].Value = (oa_GongWen_View_Record.Id = Guid.NewGuid());
								array3[1].Value = model.ColumnId;
								array3[2].Value = model.ColumnPath;
								array3[3].Value = model.Id;
								array3[4].Value = oa_GongWen_View_Record.Viewer;
								array3[5].Value = oa_GongWen_View_Record.ViewerType;
								array3[6].Value = oa_GongWen_View_Record.Mark;
								array3[7].Value = oa_GongWen_View_Record.CheckResult;
								array3[8].Value = oa_GongWen_View_Record.UpdateTime;
								array3[9].Value = oa_GongWen_View_Record.CreatTime;
								array3[10].Value = oa_GongWen_View_Record.Creator;
								array3[11].Value = oa_GongWen_View_Record.IsOver;
								array3[12].Value = oa_GongWen_View_Record.IsRead;
								array3[13].Value = model.LevelIssued;
								array3[14].Value = model.LevelInside;
								OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
						new List<OA_GongWen_Files_New>();
						stringBuilder.Clear();
						stringBuilder.Append("select Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,TypeCode,CreateTime,CreateUser from OA_GongWen_Files_New ");
						stringBuilder.Append(" where GongWenId=@GongWenId and TypeCode=" + 1.ToString());
						SqlParameter[] array4 = new SqlParameter[]
						{
							new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16)
						};
						array4[0].Value = model.Id;
						OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array4);
						SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
						DataSet dataSet = new DataSet();
						sqlDataAdapter.Fill(dataSet, "ds");
						sqlCommand.Parameters.Clear();
						if (dataSet.Tables[0].Rows.Count > 0 && IsCheck)
						{
							List<string> list = new List<string>();
							foreach (object obj in dataSet.Tables[0].Rows)
							{
								DataRow row = (DataRow)obj;
								OA_GongWen_Files_New model_file = oa_GongWen_Files_New.DataRowToModel(row);
								OA_GongWen_Files_New oa_GongWen_Files_New2 = files.Find((OA_GongWen_Files_New r) => r.FilePath == model_file.FilePath);
								if (oa_GongWen_Files_New2 != null)
								{
									list.Add("'" + model_file.Id + "'");
									files.Remove(oa_GongWen_Files_New2);
								}
							}
							stringBuilder.Clear();
							stringBuilder.Append("delete from OA_GongWen_Files_New ");
							stringBuilder.Append(string.Concat(new object[]
							{
								" where GongWenId='",
								model.Id,
								"' and TypeCode=",
								1.ToString()
							}));
							if (list.Count > 0)
							{
								stringBuilder.Append(" and Id not in (" + string.Join(",", list) + ")");
							}
							OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), null);
							sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
						}
						if (files.Count > 0 && IsCheck)
						{
							foreach (OA_GongWen_Files_New oa_GongWen_Files_New3 in files)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_Files_New(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,TypeCode,CreateTime,CreateUser)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@FileName,@FilePath,@TypeCode,@CreateTime,@CreateUser)");
								SqlParameter[] array5 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@FileName", SqlDbType.NVarChar, 200),
									new SqlParameter("@FilePath", SqlDbType.NVarChar, 500),
									new SqlParameter("@TypeCode", SqlDbType.NVarChar, 1),
									new SqlParameter("@CreateTime", SqlDbType.DateTime),
									new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16)
								};
								array5[0].Value = (oa_GongWen_Files_New3.Id = Guid.NewGuid());
								array5[1].Value = model.ColumnId;
								array5[2].Value = model.ColumnPath;
								array5[3].Value = model.Id;
								array5[4].Value = oa_GongWen_Files_New3.FileName;
								array5[5].Value = oa_GongWen_Files_New3.FilePath;
								array5[6].Value = oa_GongWen_Files_New3.TypeCode;
								array5[7].Value = DateTime.Now;
								array5[8].Value = model.Creator;
								OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array5);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
					}
					sqlTransaction.Commit();
				}
				catch (SqlException ex)
				{
					num = 0;
					sqlTransaction.Rollback();
					throw new Exception(ex.Message);
				}
				finally
				{
					sqlCommand.Dispose();
					sqlConnection.Close();
				}
			}
			return num > 0;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00016F50 File Offset: 0x00015150
		public bool IssuedGongWen(OA_GongWen_New model, List<OA_GongWen_View_Record> viewers, List<OA_GongWen_Files_New> files)
		{
			int num = 0;
			OA_GongWen_Files_New oa_GongWen_Files_New = new OA_GongWen_Files_New();
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				sqlCommand.Transaction = sqlTransaction;
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Clear();
					stringBuilder.Append("update OA_GongWen_New set ");
					stringBuilder.Append("ColumnId=@ColumnId,");
					stringBuilder.Append("ColumnPath=@ColumnPath,");
					stringBuilder.Append("Title=@Title,");
					stringBuilder.Append("GongWenNo=@GongWenNo,");
					stringBuilder.Append("ReciveTitle=@ReciveTitle,");
					stringBuilder.Append("ReciveNo=@ReciveNo,");
					stringBuilder.Append("ReciveUnit=@ReciveUnit,");
					stringBuilder.Append("ServiceUnit=@ServiceUnit,");
					stringBuilder.Append("Range=@Range,");
					stringBuilder.Append("Proofing=@Proofing,");
					stringBuilder.Append("Num=@Num,");
					stringBuilder.Append("GongWenConent=@GongWenConent,");
					stringBuilder.Append("InsidenCode=@InsidenCode,");
					stringBuilder.Append("IssuedCode=@IssuedCode,");
					stringBuilder.Append("Creator=@Creator,");
					stringBuilder.Append("CreateTime=@CreateTime,");
					stringBuilder.Append("DeliveryTime=@DeliveryTime,");
					stringBuilder.Append("Issued=@Issued,");
					stringBuilder.Append("LevelIssued=@LevelIssued,");
					stringBuilder.Append("LevelInside=@LevelInside");
					stringBuilder.Append(" where Id=@Id ");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
						new SqlParameter("@Title", SqlDbType.NVarChar, 200),
						new SqlParameter("@GongWenNo", SqlDbType.NVarChar, 150),
						new SqlParameter("@ReciveTitle", SqlDbType.NVarChar, 200),
						new SqlParameter("@ReciveNo", SqlDbType.NVarChar, 150),
						new SqlParameter("@ReciveUnit", SqlDbType.NVarChar, 150),
						new SqlParameter("@ServiceUnit", SqlDbType.NVarChar, 150),
						new SqlParameter("@Range", SqlDbType.NVarChar, 150),
						new SqlParameter("@Proofing", SqlDbType.NVarChar, 150),
						new SqlParameter("@Num", SqlDbType.NVarChar, 150),
						new SqlParameter("@GongWenConent", SqlDbType.NVarChar, -1),
						new SqlParameter("@InsidenCode", SqlDbType.NVarChar, 1),
						new SqlParameter("@IssuedCode", SqlDbType.NChar, 1),
						new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@CreateTime", SqlDbType.DateTime),
						new SqlParameter("@DeliveryTime", SqlDbType.DateTime),
						new SqlParameter("@Issued", SqlDbType.Bit, 1),
						new SqlParameter("@LevelIssued", SqlDbType.Int, 4),
						new SqlParameter("@LevelInside", SqlDbType.Int, 4),
						new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
					};
					array[0].Value = model.ColumnId;
					array[1].Value = model.ColumnPath;
					array[2].Value = model.Title;
					array[3].Value = model.GongWenNo;
					array[4].Value = model.ReciveTitle;
					array[5].Value = model.ReciveNo;
					array[6].Value = model.ReciveUnit;
					array[7].Value = model.ServiceUnit;
					array[8].Value = model.Range;
					array[9].Value = model.Proofing;
					array[10].Value = model.Num;
					array[11].Value = model.GongWenConent;
					array[12].Value = model.InsidenCode;
					array[13].Value = model.IssuedCode;
					array[14].Value = model.Creator;
					array[15].Value = model.CreateTime;
					array[16].Value = model.DeliveryTime;
					array[17].Value = model.Issued;
					array[18].Value = model.LevelIssued;
					array[19].Value = model.LevelInside;
					array[20].Value = model.Id;
					OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0)
					{
						if (viewers.Count > 0)
						{
							foreach (OA_GongWen_View_Record oa_GongWen_View_Record in viewers)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_View_Record(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,Viewer,ViewerType,Mark,CheckResult,UpdateTime,CreatTime,Creator,IsOver,IsRead,LevelIssued,LevelInside)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@Viewer,@ViewerType,@Mark,@CheckResult,@UpdateTime,@CreatTime,@Creator,@IsOver,@IsRead,@LevelIssued,@LevelInside)");
								SqlParameter[] array2 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1),
									new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
									new SqlParameter("@CheckResult", SqlDbType.Int, 4),
									new SqlParameter("@UpdateTime", SqlDbType.DateTime),
									new SqlParameter("@CreatTime", SqlDbType.DateTime),
									new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@IsOver", SqlDbType.Int, 4),
									new SqlParameter("@IsRead", SqlDbType.Int, 4),
									new SqlParameter("LevelIssued", SqlDbType.Int, 4),
									new SqlParameter("LevelInside", SqlDbType.Int, 4)
								};
								array2[0].Value = (oa_GongWen_View_Record.Id = Guid.NewGuid());
								array2[1].Value = oa_GongWen_View_Record.ColumnId;
								array2[2].Value = oa_GongWen_View_Record.ColumnPath;
								array2[3].Value = model.Id;
								array2[4].Value = oa_GongWen_View_Record.Viewer;
								array2[5].Value = oa_GongWen_View_Record.ViewerType;
								array2[6].Value = oa_GongWen_View_Record.Mark;
								array2[7].Value = oa_GongWen_View_Record.CheckResult;
								array2[8].Value = oa_GongWen_View_Record.UpdateTime;
								array2[9].Value = oa_GongWen_View_Record.CreatTime;
								array2[10].Value = oa_GongWen_View_Record.Creator;
								array2[11].Value = oa_GongWen_View_Record.IsOver;
								array2[12].Value = oa_GongWen_View_Record.IsRead;
								array2[13].Value = oa_GongWen_View_Record.LevelIssued;
								array2[14].Value = 0;
								OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
						new List<OA_GongWen_Files_New>();
						stringBuilder.Clear();
						stringBuilder.Append("select Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,TypeCode,CreateTime,CreateUser from OA_GongWen_Files_New ");
						stringBuilder.Append(" where GongWenId=@GongWenId and TypeCode=" + 2.ToString());
						SqlParameter[] array3 = new SqlParameter[]
						{
							new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16)
						};
						array3[0].Value = model.Id;
						OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
						SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
						DataSet dataSet = new DataSet();
						sqlDataAdapter.Fill(dataSet, "ds");
						sqlCommand.Parameters.Clear();
						if (dataSet.Tables[0].Rows.Count > 0)
						{
							List<string> list = new List<string>();
							foreach (object obj in dataSet.Tables[0].Rows)
							{
								DataRow row = (DataRow)obj;
								OA_GongWen_Files_New model_file = oa_GongWen_Files_New.DataRowToModel(row);
								OA_GongWen_Files_New oa_GongWen_Files_New2 = files.Find((OA_GongWen_Files_New r) => r.FilePath == model_file.FilePath);
								if (oa_GongWen_Files_New2 != null)
								{
									list.Add("'" + model_file.Id + "'");
									files.Remove(oa_GongWen_Files_New2);
								}
							}
							stringBuilder.Clear();
							stringBuilder.Append("delete from OA_GongWen_Files_New ");
							stringBuilder.Append(string.Concat(new object[]
							{
								" where GongWenId='",
								model.Id,
								"' and TypeCode=",
								2.ToString()
							}));
							if (list.Count > 0)
							{
								stringBuilder.Append(" and Id not in (" + string.Join(",", list) + ")");
							}
							OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), null);
							sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
						}
						if (files.Count > 0)
						{
							foreach (OA_GongWen_Files_New oa_GongWen_Files_New3 in files)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_Files_New(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,TypeCode,CreateTime,CreateUser)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@FileName,@FilePath,@TypeCode,@CreateTime,@CreateUser)");
								SqlParameter[] array4 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@FileName", SqlDbType.NVarChar, 200),
									new SqlParameter("@FilePath", SqlDbType.NVarChar, 500),
									new SqlParameter("@TypeCode", SqlDbType.NVarChar, 1),
									new SqlParameter("@CreateTime", SqlDbType.DateTime),
									new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16)
								};
								array4[0].Value = (oa_GongWen_Files_New3.Id = Guid.NewGuid());
								array4[1].Value = oa_GongWen_Files_New3.ColumnId;
								array4[2].Value = oa_GongWen_Files_New3.ColumnPath;
								array4[3].Value = model.Id;
								array4[4].Value = oa_GongWen_Files_New3.FileName;
								array4[5].Value = oa_GongWen_Files_New3.FilePath;
								array4[6].Value = oa_GongWen_Files_New3.TypeCode;
								array4[7].Value = oa_GongWen_Files_New3.CreateTime;
								array4[8].Value = oa_GongWen_Files_New3.CreateUser;
								OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array4);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
					}
					sqlTransaction.Commit();
				}
				catch (SqlException ex)
				{
					num = 0;
					sqlTransaction.Rollback();
					throw new Exception(ex.Message);
				}
				finally
				{
					sqlCommand.Dispose();
					sqlConnection.Close();
				}
			}
			return num > 0;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00017BF4 File Offset: 0x00015DF4
		public bool UpdateIssuedGongWen(OA_GongWen_New model, OA_GongWen_View_Record updateViewers, List<OA_GongWen_View_Record> viewers, List<OA_GongWen_Files_New> files)
		{
			int num = 0;
			OA_GongWen_Files_New oa_GongWen_Files_New = new OA_GongWen_Files_New();
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				sqlCommand.Transaction = sqlTransaction;
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Clear();
					stringBuilder.Append("update OA_GongWen_New set ");
					stringBuilder.Append("ColumnId=@ColumnId,");
					stringBuilder.Append("ColumnPath=@ColumnPath,");
					stringBuilder.Append("Title=@Title,");
					stringBuilder.Append("GongWenNo=@GongWenNo,");
					stringBuilder.Append("ReciveTitle=@ReciveTitle,");
					stringBuilder.Append("ReciveNo=@ReciveNo,");
					stringBuilder.Append("ReciveUnit=@ReciveUnit,");
					stringBuilder.Append("ServiceUnit=@ServiceUnit,");
					stringBuilder.Append("Range=@Range,");
					stringBuilder.Append("Proofing=@Proofing,");
					stringBuilder.Append("Num=@Num,");
					stringBuilder.Append("GongWenConent=@GongWenConent,");
					stringBuilder.Append("InsidenCode=@InsidenCode,");
					stringBuilder.Append("IssuedCode=@IssuedCode,");
					stringBuilder.Append("Creator=@Creator,");
					stringBuilder.Append("CreateTime=@CreateTime,");
					stringBuilder.Append("DeliveryTime=@DeliveryTime,");
					stringBuilder.Append("Issued=@Issued,");
					stringBuilder.Append("LevelIssued=@LevelIssued,");
					stringBuilder.Append("LevelInside=@LevelInside");
					stringBuilder.Append(" where Id=@Id ");
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@ColumnId", SqlDbType.Int, 4),
						new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
						new SqlParameter("@Title", SqlDbType.NVarChar, 200),
						new SqlParameter("@GongWenNo", SqlDbType.NVarChar, 150),
						new SqlParameter("@ReciveTitle", SqlDbType.NVarChar, 200),
						new SqlParameter("@ReciveNo", SqlDbType.NVarChar, 150),
						new SqlParameter("@ReciveUnit", SqlDbType.NVarChar, 150),
						new SqlParameter("@ServiceUnit", SqlDbType.NVarChar, 150),
						new SqlParameter("@Range", SqlDbType.NVarChar, 150),
						new SqlParameter("@Proofing", SqlDbType.NVarChar, 150),
						new SqlParameter("@Num", SqlDbType.NVarChar, 150),
						new SqlParameter("@GongWenConent", SqlDbType.NVarChar, -1),
						new SqlParameter("@InsidenCode", SqlDbType.NVarChar, 1),
						new SqlParameter("@IssuedCode", SqlDbType.NChar, 1),
						new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
						new SqlParameter("@CreateTime", SqlDbType.DateTime),
						new SqlParameter("@DeliveryTime", SqlDbType.DateTime),
						new SqlParameter("@Issued", SqlDbType.Bit, 1),
						new SqlParameter("@LevelIssued", SqlDbType.Int, 4),
						new SqlParameter("@LevelInside", SqlDbType.Int, 4),
						new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
					};
					array[0].Value = model.ColumnId;
					array[1].Value = model.ColumnPath;
					array[2].Value = model.Title;
					array[3].Value = model.GongWenNo;
					array[4].Value = model.ReciveTitle;
					array[5].Value = model.ReciveNo;
					array[6].Value = model.ReciveUnit;
					array[7].Value = model.ServiceUnit;
					array[8].Value = model.Range;
					array[9].Value = model.Proofing;
					array[10].Value = model.Num;
					array[11].Value = model.GongWenConent;
					array[12].Value = model.InsidenCode;
					array[13].Value = model.IssuedCode;
					array[14].Value = model.Creator;
					array[15].Value = model.CreateTime;
					array[16].Value = model.DeliveryTime;
					array[17].Value = model.Issued;
					array[18].Value = model.LevelIssued;
					array[19].Value = model.LevelInside;
					array[20].Value = model.Id;
					OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num = sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					if (num > 0)
					{
						if (updateViewers != null)
						{
							stringBuilder.Clear();
							stringBuilder.Append("update OA_GongWen_View_Record set ");
							stringBuilder.Append("ColumnId=@ColumnId,");
							stringBuilder.Append("ColumnPath=@ColumnPath,");
							stringBuilder.Append("GongWenId=@GongWenId,");
							stringBuilder.Append("Viewer=@Viewer,");
							stringBuilder.Append("ViewerType=@ViewerType,");
							stringBuilder.Append("Mark=@Mark,");
							stringBuilder.Append("CheckResult=@CheckResult,");
							stringBuilder.Append("UpdateTime=@UpdateTime,");
							stringBuilder.Append("CreatTime=@CreatTime,");
							stringBuilder.Append("Creator=@Creator,");
							stringBuilder.Append("IsOver=@IsOver,");
							stringBuilder.Append("IsRead=@IsRead,");
							stringBuilder.Append("LevelIssued=@LevelIssued,");
							stringBuilder.Append("LevelInside=@LevelInside");
							stringBuilder.Append(" where Id=@Id ");
							SqlParameter[] array2 = new SqlParameter[]
							{
								new SqlParameter("@ColumnId", SqlDbType.Int, 4),
								new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
								new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
								new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
								new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1),
								new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
								new SqlParameter("@CheckResult", SqlDbType.Int, 4),
								new SqlParameter("@UpdateTime", SqlDbType.DateTime),
								new SqlParameter("@CreatTime", SqlDbType.DateTime),
								new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
								new SqlParameter("@IsOver", SqlDbType.Int, 4),
								new SqlParameter("@IsRead", SqlDbType.Int, 4),
								new SqlParameter("LevelIssued", SqlDbType.Int, 4),
								new SqlParameter("LevelInside", SqlDbType.Int, 4),
								new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
							};
							array2[0].Value = updateViewers.ColumnId;
							array2[1].Value = updateViewers.ColumnPath;
							array2[2].Value = updateViewers.GongWenId;
							array2[3].Value = updateViewers.Viewer;
							array2[4].Value = updateViewers.ViewerType;
							array2[5].Value = updateViewers.Mark;
							array2[6].Value = updateViewers.CheckResult;
							array2[7].Value = updateViewers.UpdateTime;
							array2[8].Value = updateViewers.CreatTime;
							array2[9].Value = updateViewers.Creator;
							array2[10].Value = updateViewers.IsOver;
							array2[11].Value = updateViewers.IsRead;
							array2[12].Value = updateViewers.LevelIssued;
							array2[13].Value = updateViewers.LevelInside;
							array2[14].Value = updateViewers.Id;
							OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
							sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
						}
						if (viewers.Count > 0)
						{
							foreach (OA_GongWen_View_Record oa_GongWen_View_Record in viewers)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_View_Record(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,Viewer,ViewerType,Mark,CheckResult,UpdateTime,CreatTime,Creator,IsOver,IsRead,LevelIssued,LevelInside)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@Viewer,@ViewerType,@Mark,@CheckResult,@UpdateTime,@CreatTime,@Creator,@IsOver,@IsRead,@LevelIssued,@LevelInside)");
								SqlParameter[] array3 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@Viewer", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ViewerType", SqlDbType.NVarChar, 1),
									new SqlParameter("@Mark", SqlDbType.NVarChar, 2000),
									new SqlParameter("@CheckResult", SqlDbType.Int, 4),
									new SqlParameter("@UpdateTime", SqlDbType.DateTime),
									new SqlParameter("@CreatTime", SqlDbType.DateTime),
									new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@IsOver", SqlDbType.Int, 4),
									new SqlParameter("@IsRead", SqlDbType.Int, 4),
									new SqlParameter("LevelIssued", SqlDbType.Int, 4),
									new SqlParameter("LevelInside", SqlDbType.Int, 4)
								};
								array3[0].Value = oa_GongWen_View_Record.Id;
								array3[1].Value = oa_GongWen_View_Record.ColumnId;
								array3[2].Value = oa_GongWen_View_Record.ColumnPath;
								array3[3].Value = model.Id;
								array3[4].Value = oa_GongWen_View_Record.Viewer;
								array3[5].Value = oa_GongWen_View_Record.ViewerType;
								array3[6].Value = oa_GongWen_View_Record.Mark;
								array3[7].Value = oa_GongWen_View_Record.CheckResult;
								array3[8].Value = oa_GongWen_View_Record.UpdateTime;
								array3[9].Value = oa_GongWen_View_Record.CreatTime;
								array3[10].Value = oa_GongWen_View_Record.Creator;
								array3[11].Value = oa_GongWen_View_Record.IsOver;
								array3[12].Value = oa_GongWen_View_Record.IsRead;
								array3[13].Value = oa_GongWen_View_Record.LevelIssued;
								array3[14].Value = 0;
								OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array3);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
						new List<OA_GongWen_Files_New>();
						stringBuilder.Clear();
						stringBuilder.Append("select Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,TypeCode,CreateTime,CreateUser from OA_GongWen_Files_New ");
						stringBuilder.Append(" where GongWenId=@GongWenId and TypeCode=" + 2.ToString());
						SqlParameter[] array4 = new SqlParameter[]
						{
							new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16)
						};
						array4[0].Value = model.Id;
						OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array4);
						SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
						DataSet dataSet = new DataSet();
						sqlDataAdapter.Fill(dataSet, "ds");
						sqlCommand.Parameters.Clear();
						if (dataSet.Tables[0].Rows.Count > 0)
						{
							List<string> list = new List<string>();
							foreach (object obj in dataSet.Tables[0].Rows)
							{
								DataRow row = (DataRow)obj;
								OA_GongWen_Files_New model_file = oa_GongWen_Files_New.DataRowToModel(row);
								OA_GongWen_Files_New oa_GongWen_Files_New2 = files.Find((OA_GongWen_Files_New r) => r.FilePath == model_file.FilePath);
								if (oa_GongWen_Files_New2 != null)
								{
									list.Add("'" + model_file.Id + "'");
									files.Remove(oa_GongWen_Files_New2);
								}
							}
							stringBuilder.Clear();
							stringBuilder.Append("delete from OA_GongWen_Files_New ");
							stringBuilder.Append(string.Concat(new object[]
							{
								" where GongWenId='",
								model.Id,
								"' and TypeCode=",
								2.ToString()
							}));
							if (list.Count > 0)
							{
								stringBuilder.Append(" and Id not in (" + string.Join(",", list) + ")");
							}
							OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), null);
							sqlCommand.ExecuteNonQuery();
							sqlCommand.Parameters.Clear();
						}
						if (files.Count > 0)
						{
							foreach (OA_GongWen_Files_New oa_GongWen_Files_New3 in files)
							{
								stringBuilder.Clear();
								stringBuilder.Append("insert into OA_GongWen_Files_New(");
								stringBuilder.Append("Id,ColumnId,ColumnPath,GongWenId,FileName,FilePath,TypeCode,CreateTime,CreateUser)");
								stringBuilder.Append(" values (");
								stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@GongWenId,@FileName,@FilePath,@TypeCode,@CreateTime,@CreateUser)");
								SqlParameter[] array5 = new SqlParameter[]
								{
									new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@ColumnId", SqlDbType.Int, 4),
									new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
									new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16),
									new SqlParameter("@FileName", SqlDbType.NVarChar, 200),
									new SqlParameter("@FilePath", SqlDbType.NVarChar, 500),
									new SqlParameter("@TypeCode", SqlDbType.NVarChar, 1),
									new SqlParameter("@CreateTime", SqlDbType.DateTime),
									new SqlParameter("@CreateUser", SqlDbType.UniqueIdentifier, 16)
								};
								array5[0].Value = (oa_GongWen_Files_New3.Id = Guid.NewGuid());
								array5[1].Value = oa_GongWen_Files_New3.ColumnId;
								array5[2].Value = oa_GongWen_Files_New3.ColumnPath;
								array5[3].Value = model.Id;
								array5[4].Value = oa_GongWen_Files_New3.FileName;
								array5[5].Value = oa_GongWen_Files_New3.FilePath;
								array5[6].Value = oa_GongWen_Files_New3.TypeCode;
								array5[7].Value = model.CreateTime;
								array5[8].Value = model.Creator;
								OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array5);
								sqlCommand.ExecuteNonQuery();
								sqlCommand.Parameters.Clear();
							}
						}
					}
					sqlTransaction.Commit();
				}
				catch (SqlException ex)
				{
					num = 0;
					sqlTransaction.Rollback();
					throw new Exception(ex.Message);
				}
				finally
				{
					sqlCommand.Dispose();
					sqlConnection.Close();
				}
			}
			return num > 0;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00018BA8 File Offset: 0x00016DA8
		public bool Delete(Guid Id)
		{
			int num = 0;
			using (SqlConnection sqlConnection = new SqlConnection(DbHelperSQL.Connection[0]))
			{
				sqlConnection.Open();
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.Connection = sqlConnection;
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction(IsolationLevel.Serializable);
				sqlCommand.Transaction = sqlTransaction;
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					SqlParameter[] array = new SqlParameter[]
					{
						new SqlParameter("@GongWenId", SqlDbType.UniqueIdentifier, 16)
					};
					array[0].Value = Id;
					stringBuilder.Append("delete from OA_GongWen_Operations ");
					stringBuilder.Append(" where GongWenId=@GongWenId ");
					OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num += sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					stringBuilder.Clear();
					stringBuilder.Append("delete from OA_GongWen_View_Record ");
					stringBuilder.Append(" where GongWenId=@GongWenId ");
					OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num += sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					stringBuilder.Clear();
					stringBuilder.Append("delete from OA_GongWen_Files_New ");
					stringBuilder.Append(" where GongWenId=@GongWenId ");
					OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array);
					num += sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					stringBuilder.Clear();
					stringBuilder.Append("delete from OA_GongWen_New ");
					stringBuilder.Append(" where Id=@Id ");
					SqlParameter[] array2 = new SqlParameter[]
					{
						new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
					};
					array2[0].Value = Id;
					OA_GongWen_New.PrepareCommand(sqlCommand, sqlConnection, null, stringBuilder.ToString(), array2);
					num += sqlCommand.ExecuteNonQuery();
					sqlCommand.Parameters.Clear();
					sqlTransaction.Commit();
				}
				catch (SqlException ex)
				{
					num = 0;
					sqlTransaction.Rollback();
					throw new Exception(ex.Message);
				}
				finally
				{
					sqlCommand.Dispose();
					sqlConnection.Close();
				}
			}
			return num > 0;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00018DEC File Offset: 0x00016FEC
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_GongWen_New ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00018E38 File Offset: 0x00017038
		public OA_GongWen_New GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,Title,GongWenNo,ReciveTitle,ReciveNo,ReciveUnit,ServiceUnit,Range,Proofing,Num,GongWenConent,InsidenCode,IssuedCode,Creator,CreateTime,DeliveryTime,Issued,LevelIssued,LevelInside from OA_GongWen_New ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			new OA_GongWen_New();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00018ED8 File Offset: 0x000170D8
		public OA_GongWen_New DataRowToModel(DataRow row)
		{
			OA_GongWen_New oa_GongWen_New = new OA_GongWen_New();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					oa_GongWen_New.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					oa_GongWen_New.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					oa_GongWen_New.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Title"] != null)
				{
					oa_GongWen_New.Title = row["Title"].ToString();
				}
				if (row["GongWenNo"] != null)
				{
					oa_GongWen_New.GongWenNo = row["GongWenNo"].ToString();
				}
				if (row["ReciveTitle"] != null)
				{
					oa_GongWen_New.ReciveTitle = row["ReciveTitle"].ToString();
				}
				if (row["ReciveNo"] != null)
				{
					oa_GongWen_New.ReciveNo = row["ReciveNo"].ToString();
				}
				if (row["ReciveUnit"] != null)
				{
					oa_GongWen_New.ReciveUnit = row["ReciveUnit"].ToString();
				}
				if (row["ServiceUnit"] != null)
				{
					oa_GongWen_New.ServiceUnit = row["ServiceUnit"].ToString();
				}
				if (row["Range"] != null)
				{
					oa_GongWen_New.Range = row["Range"].ToString();
				}
				if (row["Proofing"] != null)
				{
					oa_GongWen_New.Proofing = row["Proofing"].ToString();
				}
				if (row["Num"] != null)
				{
					oa_GongWen_New.Num = row["Num"].ToString();
				}
				if (row["GongWenConent"] != null)
				{
					oa_GongWen_New.GongWenConent = row["GongWenConent"].ToString();
				}
				if (row["InsidenCode"] != null)
				{
					oa_GongWen_New.InsidenCode = row["InsidenCode"].ToString();
				}
				if (row["IssuedCode"] != null)
				{
					oa_GongWen_New.IssuedCode = row["IssuedCode"].ToString();
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					oa_GongWen_New.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_GongWen_New.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
				if (row["DeliveryTime"] != null && row["DeliveryTime"].ToString() != "")
				{
					oa_GongWen_New.DeliveryTime = new DateTime?(DateTime.Parse(row["DeliveryTime"].ToString()));
				}
				if (row["Issued"] != null && row["Issued"].ToString() != "")
				{
					if (row["Issued"].ToString() == "1" || row["Issued"].ToString().ToLower() == "true")
					{
						oa_GongWen_New.Issued = true;
					}
					else
					{
						oa_GongWen_New.Issued = false;
					}
				}
				if (row["LevelIssued"] != null && row["LevelIssued"].ToString() != "")
				{
					oa_GongWen_New.LevelIssued = Convert.ToInt32(row["LevelIssued"].ToString());
				}
				if (row["LevelInside"] != null && row["LevelInside"].ToString() != "")
				{
					oa_GongWen_New.LevelInside = Convert.ToInt32(row["LevelInside"].ToString());
				}
			}
			return oa_GongWen_New;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00019310 File Offset: 0x00017510
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,Title,GongWenNo,ReciveTitle,ReciveNo,ReciveUnit,ServiceUnit,Range,Proofing,Num,GongWenConent,InsidenCode,IssuedCode,Creator,CreateTime,DeliveryTime,Issued,LevelIssued,LevelInside ");
			stringBuilder.Append(" FROM OA_GongWen_New ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0001936C File Offset: 0x0001756C
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,Title,GongWenNo,ReciveTitle,ReciveNo,ReciveUnit,ServiceUnit,Range,Proofing,Num,GongWenConent,InsidenCode,IssuedCode,Creator,CreateTime,DeliveryTime,Issued,LevelIssued,LevelInside ");
			stringBuilder.Append(" FROM OA_GongWen_New a");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00019404 File Offset: 0x00017604
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_GongWen_New ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00019460 File Offset: 0x00017660
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_GongWen_New T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00019514 File Offset: 0x00017714
		private static void PrepareCommand(SqlCommand cmd, SqlConnection conn, SqlTransaction trans, string cmdText, SqlParameter[] cmdParms)
		{
			if (conn.State != ConnectionState.Open)
			{
				conn.Open();
			}
			cmd.Connection = conn;
			cmd.CommandText = cmdText;
			if (trans != null)
			{
				cmd.Transaction = trans;
			}
			cmd.CommandType = CommandType.Text;
			if (cmdParms != null)
			{
				foreach (SqlParameter sqlParameter in cmdParms)
				{
					if ((sqlParameter.Direction == ParameterDirection.InputOutput || sqlParameter.Direction == ParameterDirection.Input) && sqlParameter.Value == null)
					{
						sqlParameter.Value = DBNull.Value;
					}
					cmd.Parameters.Add(sqlParameter);
				}
			}
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0001959C File Offset: 0x0001779C
		public bool Exists(Guid Id, string GongWenNo, int ColumnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_GongWen_New");
			stringBuilder.Append(" where Id!=@Id and GongWenNo=@GongWenNo and ColumnId=@ColumnId");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@GongWenNo", SqlDbType.NVarChar, 500),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = Id;
			array[1].Value = GongWenNo;
			array[2].Value = ColumnId;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}
	}
}
