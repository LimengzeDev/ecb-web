using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000046 RID: 70
	public class OA_MailReceiptFiles
	{
		// Token: 0x060003B0 RID: 944 RVA: 0x0003DB68 File Offset: 0x0003BD68
		public bool Exists(int ReceiptID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_MailReceiptFiles");
			stringBuilder.Append(" where ReceiptID=@ReceiptID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ReceiptID", SqlDbType.Int, 4)
			};
			array[0].Value = ReceiptID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0003DBC8 File Offset: 0x0003BDC8
		public int Add(OA_MailReceiptFiles model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_MailReceiptFiles(");
			stringBuilder.Append("ReceiveID,FileName,FileType,FileSize,FilePath,CreateTime,IsDelete)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ReceiveID,@FileName,@FileType,@FileSize,@FilePath,@CreateTime,@IsDelete)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ReceiveID", SqlDbType.Int, 4),
				new SqlParameter("@FileName", SqlDbType.VarChar, 50),
				new SqlParameter("@FileType", SqlDbType.VarChar, 50),
				new SqlParameter("@FileSize", SqlDbType.Int, 4),
				new SqlParameter("@FilePath", SqlDbType.VarChar, 255),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1)
			};
			array[0].Value = model.ReceiveID;
			array[1].Value = model.FileName;
			array[2].Value = model.FileType;
			array[3].Value = model.FileSize;
			array[4].Value = model.FilePath;
			array[5].Value = model.CreateTime;
			array[6].Value = model.IsDelete;
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), array, null);
			if (single == null)
			{
				return 0;
			}
			return Convert.ToInt32(single);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0003DD20 File Offset: 0x0003BF20
		public bool Update(OA_MailReceiptFiles model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_MailReceiptFiles set ");
			stringBuilder.Append("ReceiveID=@ReceiveID,");
			stringBuilder.Append("FileName=@FileName,");
			stringBuilder.Append("FileType=@FileType,");
			stringBuilder.Append("FileSize=@FileSize,");
			stringBuilder.Append("FilePath=@FilePath,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("IsDelete=@IsDelete");
			stringBuilder.Append(" where ReceiptID=@ReceiptID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ReceiveID", SqlDbType.Int, 4),
				new SqlParameter("@FileName", SqlDbType.VarChar, 50),
				new SqlParameter("@FileType", SqlDbType.VarChar, 50),
				new SqlParameter("@FileSize", SqlDbType.Int, 4),
				new SqlParameter("@FilePath", SqlDbType.VarChar, 255),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@ReceiptID", SqlDbType.Int, 4)
			};
			array[0].Value = model.ReceiveID;
			array[1].Value = model.FileName;
			array[2].Value = model.FileType;
			array[3].Value = model.FileSize;
			array[4].Value = model.FilePath;
			array[5].Value = model.CreateTime;
			array[6].Value = model.IsDelete;
			array[7].Value = model.ReceiptID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0003DEC8 File Offset: 0x0003C0C8
		public bool Delete(int ReceiptID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_MailReceiptFiles ");
			stringBuilder.Append(" where ReceiptID=@ReceiptID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ReceiptID", SqlDbType.Int, 4)
			};
			array[0].Value = ReceiptID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0003DF30 File Offset: 0x0003C130
		public bool DeleteList(string ReceiptIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_MailReceiptFiles ");
			stringBuilder.Append(" where ReceiptID in (" + ReceiptIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0003DF7C File Offset: 0x0003C17C
		public OA_MailReceiptFiles GetModel(int ReceiptID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ReceiptID,ReceiveID,FileName,FileType,FileSize,FilePath,CreateTime,IsDelete from OA_MailReceiptFiles ");
			stringBuilder.Append(" where ReceiptID=@ReceiptID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ReceiptID", SqlDbType.Int, 4)
			};
			array[0].Value = ReceiptID;
			new OA_MailReceiptFiles();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0003E01C File Offset: 0x0003C21C
		public OA_MailReceiptFiles DataRowToModel(DataRow row)
		{
			OA_MailReceiptFiles oa_MailReceiptFiles = new OA_MailReceiptFiles();
			if (row != null)
			{
				if (row["ReceiptID"] != null && row["ReceiptID"].ToString() != "")
				{
					oa_MailReceiptFiles.ReceiptID = int.Parse(row["ReceiptID"].ToString());
				}
				if (row["ReceiveID"] != null && row["ReceiveID"].ToString() != "")
				{
					oa_MailReceiptFiles.ReceiveID = new int?(int.Parse(row["ReceiveID"].ToString()));
				}
				if (row["FileName"] != null)
				{
					oa_MailReceiptFiles.FileName = row["FileName"].ToString();
				}
				if (row["FileType"] != null)
				{
					oa_MailReceiptFiles.FileType = row["FileType"].ToString();
				}
				if (row["FileSize"] != null && row["FileSize"].ToString() != "")
				{
					oa_MailReceiptFiles.FileSize = new int?(int.Parse(row["FileSize"].ToString()));
				}
				if (row["FilePath"] != null)
				{
					oa_MailReceiptFiles.FilePath = row["FilePath"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_MailReceiptFiles.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["IsDelete"] != null && row["IsDelete"].ToString() != "")
				{
					if (row["IsDelete"].ToString() == "1" || row["IsDelete"].ToString().ToLower() == "true")
					{
						oa_MailReceiptFiles.IsDelete = true;
					}
					else
					{
						oa_MailReceiptFiles.IsDelete = false;
					}
				}
			}
			return oa_MailReceiptFiles;
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0003E234 File Offset: 0x0003C434
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ReceiptID,ReceiveID,FileName,FileType,FileSize,FilePath,CreateTime,IsDelete ");
			stringBuilder.Append(" FROM OA_MailReceiptFiles ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0003E290 File Offset: 0x0003C490
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ReceiptID,ReceiveID,FileName,FileType,FileSize,FilePath,CreateTime,IsDelete ");
			stringBuilder.Append(" FROM OA_MailReceiptFiles ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0003E328 File Offset: 0x0003C528
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_MailReceiptFiles ");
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

		// Token: 0x060003BA RID: 954 RVA: 0x0003E384 File Offset: 0x0003C584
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
				stringBuilder.Append("order by T.ReceiptID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_MailReceiptFiles T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
