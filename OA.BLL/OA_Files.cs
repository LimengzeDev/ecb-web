using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using OA.Model;
using YunEdu.DBUtility;

namespace OA.BLL
{
	// Token: 0x02000037 RID: 55
	public class OA_Files
	{
		// Token: 0x060002D8 RID: 728 RVA: 0x000327B0 File Offset: 0x000309B0
		public bool Exists(int FileID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from OA_Files");
			stringBuilder.Append(" where FileID=@FileID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FileID", SqlDbType.Int, 4)
			};
			array[0].Value = FileID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00032810 File Offset: 0x00030A10
		public int Add(OA_Files model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into OA_Files(");
			stringBuilder.Append("MailID,FileName,FileType,FileSize,FilePath,CreateTime,IsDelete)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@MailID,@FileName,@FileType,@FileSize,@FilePath,@CreateTime,@IsDelete)");
			stringBuilder.Append(";select @@IDENTITY");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MailID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FileName", SqlDbType.VarChar, 50),
				new SqlParameter("@FileType", SqlDbType.VarChar, 20),
				new SqlParameter("@FileSize", SqlDbType.Int, 4),
				new SqlParameter("@FilePath", SqlDbType.VarChar, 255),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1)
			};
			array[0].Value = model.MailID;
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

		// Token: 0x060002DA RID: 730 RVA: 0x0003296C File Offset: 0x00030B6C
		public bool Update(OA_Files model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update OA_Files set ");
			stringBuilder.Append("MailID=@MailID,");
			stringBuilder.Append("FileName=@FileName,");
			stringBuilder.Append("FileType=@FileType,");
			stringBuilder.Append("FileSize=@FileSize,");
			stringBuilder.Append("FilePath=@FilePath,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("IsDelete=@IsDelete");
			stringBuilder.Append(" where FileID=@FileID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MailID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@FileName", SqlDbType.VarChar, 50),
				new SqlParameter("@FileType", SqlDbType.VarChar, 20),
				new SqlParameter("@FileSize", SqlDbType.Int, 4),
				new SqlParameter("@FilePath", SqlDbType.VarChar, 255),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@IsDelete", SqlDbType.Bit, 1),
				new SqlParameter("@FileID", SqlDbType.Int, 4)
			};
			array[0].Value = model.MailID;
			array[1].Value = model.FileName;
			array[2].Value = model.FileType;
			array[3].Value = model.FileSize;
			array[4].Value = model.FilePath;
			array[5].Value = model.CreateTime;
			array[6].Value = model.IsDelete;
			array[7].Value = model.FileID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00032B14 File Offset: 0x00030D14
		public bool Delete(int FileID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Files ");
			stringBuilder.Append(" where FileID=@FileID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FileID", SqlDbType.Int, 4)
			};
			array[0].Value = FileID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00032B7C File Offset: 0x00030D7C
		public bool DeleteList(string FileIDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from OA_Files ");
			stringBuilder.Append(" where FileID in (" + FileIDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00032BC8 File Offset: 0x00030DC8
		public OA_Files GetModel(int FileID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 FileID,MailID,FileName,FileType,FileSize,FilePath,CreateTime,IsDelete from OA_Files ");
			stringBuilder.Append(" where FileID=@FileID");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@FileID", SqlDbType.Int, 4)
			};
			array[0].Value = FileID;
			new OA_Files();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			return null;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00032C68 File Offset: 0x00030E68
		public OA_Files DataRowToModel(DataRow row)
		{
			OA_Files oa_Files = new OA_Files();
			if (row != null)
			{
				if (row["FileID"] != null && row["FileID"].ToString() != "")
				{
					oa_Files.FileID = int.Parse(row["FileID"].ToString());
				}
				if (row["MailID"] != null && row["MailID"].ToString() != "")
				{
					oa_Files.MailID = new Guid(row["MailID"].ToString());
				}
				if (row["FileName"] != null)
				{
					oa_Files.FileName = row["FileName"].ToString();
				}
				if (row["FileType"] != null)
				{
					oa_Files.FileType = row["FileType"].ToString();
				}
				if (row["FileSize"] != null && row["FileSize"].ToString() != "")
				{
					oa_Files.FileSize = new int?(int.Parse(row["FileSize"].ToString()));
				}
				if (row["FilePath"] != null)
				{
					oa_Files.FilePath = row["FilePath"].ToString();
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					oa_Files.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
				if (row["IsDelete"] != null && row["IsDelete"].ToString() != "")
				{
					if (row["IsDelete"].ToString() == "1" || row["IsDelete"].ToString().ToLower() == "true")
					{
						oa_Files.IsDelete = true;
					}
					else
					{
						oa_Files.IsDelete = false;
					}
				}
			}
			return oa_Files;
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00032E7C File Offset: 0x0003107C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select FileID,MailID,FileName,FileType,FileSize,FilePath,CreateTime,IsDelete ");
			stringBuilder.Append(" FROM OA_Files ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00032ED8 File Offset: 0x000310D8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" FileID,MailID,FileName,FileType,FileSize,FilePath,CreateTime,IsDelete ");
			stringBuilder.Append(" FROM OA_Files ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00032F70 File Offset: 0x00031170
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM OA_Files ");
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

		// Token: 0x060002E2 RID: 738 RVA: 0x00032FCC File Offset: 0x000311CC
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
				stringBuilder.Append("order by T.FileID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from OA_Files T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00033080 File Offset: 0x00031280
		public bool Delete(Guid MailId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@MailId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = MailId;
			string sqlstring = "DELETE FROM OA_Files where MailID=@MailId";
			int num = DbHelperSQL.ExecuteSql(sqlstring, array, null);
			return num > 0;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x000330CC File Offset: 0x000312CC
		public List<OA_Files> GetModelList(string strWhere)
		{
			DataSet list = this.GetList(strWhere);
			return this.DataTableToList(list.Tables[0]);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x000330F4 File Offset: 0x000312F4
		public List<OA_Files> DataTableToList(DataTable dt)
		{
			List<OA_Files> list = new List<OA_Files>();
			int count = dt.Rows.Count;
			if (count > 0)
			{
				for (int i = 0; i < count; i++)
				{
					OA_Files oa_Files = this.DataRowToModel(dt.Rows[i]);
					if (oa_Files != null)
					{
						list.Add(oa_Files);
					}
				}
			}
			return list;
		}
	}
}
