using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using SC.Model;
using YunEdu.DBUtility;

namespace SC.BLL
{
	// Token: 0x02000003 RID: 3
	public class SC_Record
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002F0C File Offset: 0x0000110C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from SC_Record");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002F74 File Offset: 0x00001174
		public bool Add(SC_Record model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into SC_Record(");
			stringBuilder.Append("Id,ColumnID,ColumnPath,Title,SubTitle,Remark,BeginDate,EndDate,SchoolYear,TermId,Creator,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnID,@ColumnPath,@Title,@SubTitle,@Remark,@BeginDate,@EndDate,@SchoolYear,@TermId,@Creator,@CreateTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Title", SqlDbType.NVarChar, 200),
				new SqlParameter("@SubTitle", SqlDbType.NVarChar, 200),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 500),
				new SqlParameter("@BeginDate", SqlDbType.Date, 3),
				new SqlParameter("@EndDate", SqlDbType.Date, 3),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnID;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Title;
			array[4].Value = model.SubTitle;
			array[5].Value = model.Remark;
			array[6].Value = model.BeginDate;
			array[7].Value = model.EndDate;
			array[8].Value = model.SchoolYear;
			array[9].Value = model.TermId;
			array[10].Value = model.Creator;
			array[11].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000031A4 File Offset: 0x000013A4
		public bool Update(SC_Record model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update SC_Record set ");
			stringBuilder.Append("ColumnID=@ColumnID,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Title=@Title,");
			stringBuilder.Append("SubTitle=@SubTitle,");
			stringBuilder.Append("Remark=@Remark,");
			stringBuilder.Append("BeginDate=@BeginDate,");
			stringBuilder.Append("EndDate=@EndDate,");
			stringBuilder.Append("SchoolYear=@SchoolYear,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnID", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@Title", SqlDbType.NVarChar, 200),
				new SqlParameter("@SubTitle", SqlDbType.NVarChar, 200),
				new SqlParameter("@Remark", SqlDbType.NVarChar, 500),
				new SqlParameter("@BeginDate", SqlDbType.Date, 3),
				new SqlParameter("@EndDate", SqlDbType.Date, 3),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnID;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Title;
			array[3].Value = model.SubTitle;
			array[4].Value = model.Remark;
			array[5].Value = model.BeginDate;
			array[6].Value = model.EndDate;
			array[7].Value = model.SchoolYear;
			array[8].Value = model.TermId;
			array[9].Value = model.Creator;
			array[10].Value = model.CreateTime;
			array[11].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00003440 File Offset: 0x00001640
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from SC_Record ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000034C0 File Offset: 0x000016C0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from SC_Record ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000351C File Offset: 0x0000171C
		public SC_Record GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnID,ColumnPath,Title,SubTitle,Remark,BeginDate,EndDate,SchoolYear,TermId,Creator,CreateTime from SC_Record ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			SC_Record sc_Record = new SC_Record();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			SC_Record result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000035D4 File Offset: 0x000017D4
		public SC_Record DataRowToModel(DataRow row)
		{
			SC_Record sc_Record = new SC_Record();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					sc_Record.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnID"] != null && row["ColumnID"].ToString() != "")
				{
					sc_Record.ColumnID = int.Parse(row["ColumnID"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					sc_Record.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["Title"] != null)
				{
					sc_Record.Title = row["Title"].ToString();
				}
				if (row["SubTitle"] != null)
				{
					sc_Record.SubTitle = row["SubTitle"].ToString();
				}
				if (row["Remark"] != null)
				{
					sc_Record.Remark = row["Remark"].ToString();
				}
				if (row["BeginDate"] != null && row["BeginDate"].ToString() != "")
				{
					sc_Record.BeginDate = new DateTime?(DateTime.Parse(row["BeginDate"].ToString()));
				}
				if (row["EndDate"] != null && row["EndDate"].ToString() != "")
				{
					sc_Record.EndDate = new DateTime?(DateTime.Parse(row["EndDate"].ToString()));
				}
				if (row["SchoolYear"] != null)
				{
					sc_Record.SchoolYear = row["SchoolYear"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					sc_Record.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					sc_Record.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					sc_Record.CreateTime = new DateTime?(DateTime.Parse(row["CreateTime"].ToString()));
				}
			}
			return sc_Record;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00003910 File Offset: 0x00001B10
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnID,ColumnPath,Title,SubTitle,Remark,BeginDate,EndDate,SchoolYear,TermId,Creator,CreateTime ");
			stringBuilder.Append(" FROM SC_Record ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003978 File Offset: 0x00001B78
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnID,ColumnPath,Title,SubTitle,Remark,BeginDate,EndDate,SchoolYear,TermId,Creator,CreateTime ");
			stringBuilder.Append(" FROM SC_Record ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00003A24 File Offset: 0x00001C24
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM SC_Record ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003A98 File Offset: 0x00001C98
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
			stringBuilder.Append(")AS Row, T.*  from SC_Record T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00003B5C File Offset: 0x00001D5C
		public bool CopyFromModel(Guid id, int ColumnId, Guid UserId)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ColumnId;
			array[1].Value = id;
			array[2].Value = UserId;
			int num = 0;
			DbHelperSQL.RunProcedure("UP_SC_Record_Copy", array, out num, null);
			return num > 0;
		}
	}
}
