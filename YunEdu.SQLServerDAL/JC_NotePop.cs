using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using YunEdu.DBUtility;
using YunEdu.IDAL;
using YunEdu.Model;

namespace YunEdu.SQLServerDAL
{
	// Token: 0x0200001F RID: 31
	public class JC_NotePop : IJC_NotePop
	{
		// Token: 0x060001AF RID: 431 RVA: 0x0001AFEC File Offset: 0x000191EC
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from JC_NotePop");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0001B054 File Offset: 0x00019254
		public bool Add(JC_NotePop model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into JC_NotePop(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,Title,NoteContent,RoleLevels,IsEnable,Creator,CreateTime)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@NoteContent,@RoleLevels,@IsEnable,@Creator,@CreateTime)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@Title", SqlDbType.NVarChar, 150),
				new SqlParameter("@NoteContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@RoleLevels", SqlDbType.NVarChar, 20),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Title;
			array[4].Value = model.NoteContent;
			array[5].Value = model.RoleLevels;
			array[6].Value = model.IsEnable;
			array[7].Value = model.Creator;
			array[8].Value = model.CreateTime;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0001B208 File Offset: 0x00019408
		public bool Update(JC_NotePop model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update JC_NotePop set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("NoteContent=@NoteContent,");
			stringBuilder.Append("RoleLevels=@RoleLevels,");
			stringBuilder.Append("IsEnable=@IsEnable,");
			stringBuilder.Append("Creator=@Creator,");
			stringBuilder.Append("CreateTime=@CreateTime,");
			stringBuilder.Append("Title=@Title");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 50),
				new SqlParameter("@NoteContent", SqlDbType.NVarChar, -1),
				new SqlParameter("@RoleLevels", SqlDbType.NVarChar, 20),
				new SqlParameter("@IsEnable", SqlDbType.Bit, 1),
				new SqlParameter("@Creator", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@CreateTime", SqlDbType.DateTime),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.NoteContent;
			array[3].Value = model.RoleLevels;
			array[4].Value = model.IsEnable;
			array[5].Value = model.Creator;
			array[6].Value = model.CreateTime;
			array[7].Value = model.Title;
			array[8].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0001B3F0 File Offset: 0x000195F0
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_NotePop ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0001B470 File Offset: 0x00019670
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from JC_NotePop ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0001B4CC File Offset: 0x000196CC
		public JC_NotePop GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,NoteContent,RoleLevels,IsEnable,Creator,CreateTime,Title from JC_NotePop ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			JC_NotePop jc_NotePop = new JC_NotePop();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_NotePop result;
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

		// Token: 0x060001B5 RID: 437 RVA: 0x0001B584 File Offset: 0x00019784
		public JC_NotePop DataRowToModel(DataRow row)
		{
			JC_NotePop jc_NotePop = new JC_NotePop();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					jc_NotePop.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					jc_NotePop.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					jc_NotePop.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["NoteContent"] != null)
				{
					jc_NotePop.NoteContent = row["NoteContent"].ToString();
				}
				if (row["RoleLevels"] != null)
				{
					jc_NotePop.RoleLevels = row["RoleLevels"].ToString();
				}
				if (row["IsEnable"] != null && row["IsEnable"].ToString() != "")
				{
					if (row["IsEnable"].ToString() == "1" || row["IsEnable"].ToString().ToLower() == "true")
					{
						jc_NotePop.IsEnable = true;
					}
					else
					{
						jc_NotePop.IsEnable = false;
					}
				}
				if (row["Creator"] != null && row["Creator"].ToString() != "")
				{
					jc_NotePop.Creator = new Guid(row["Creator"].ToString());
				}
				if (row["CreateTime"] != null && row["CreateTime"].ToString() != "")
				{
					jc_NotePop.CreateTime = DateTime.Parse(row["CreateTime"].ToString());
				}
				if (row["Title"] != null)
				{
					jc_NotePop.Title = row["Title"].ToString();
				}
			}
			return jc_NotePop;
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0001B828 File Offset: 0x00019A28
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,NoteContent,RoleLevels,IsEnable,Creator,CreateTime,Title ");
			stringBuilder.Append(" FROM JC_NotePop ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0001B890 File Offset: 0x00019A90
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,NoteContent,RoleLevels,IsEnable,Creator,CreateTime,Title ");
			stringBuilder.Append(" FROM JC_NotePop ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0001B93C File Offset: 0x00019B3C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM JC_NotePop ");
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

		// Token: 0x060001B9 RID: 441 RVA: 0x0001B9B0 File Offset: 0x00019BB0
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
			stringBuilder.Append(")AS Row, T.*  from JC_NotePop T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0001BA74 File Offset: 0x00019C74
		public JC_NotePop GetEnabled(int columnId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,NoteContent,RoleLevels,IsEnable,Creator,CreateTime,Title from JC_NotePop ");
			stringBuilder.Append(" where ColumnId=@ColumnId and IsEnable=1 ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4)
			};
			array[0].Value = columnId;
			JC_NotePopRead jc_NotePopRead = new JC_NotePopRead();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			JC_NotePop result;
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

		// Token: 0x060001BB RID: 443 RVA: 0x0001BB2C File Offset: 0x00019D2C
		public bool SetEnabled(Guid id)
		{
			bool result = false;
			JC_NotePop model = this.GetModel(id);
			if (model != null)
			{
				int num = DbHelperSQL.ExecuteSqlTran(new ArrayList
				{
					"update JC_NotePop set IsEnable=0 where ColumnId=" + model.ColumnId,
					"update JC_NotePop set IsEnable=1 where Id='" + model.Id + "'"
				}, null);
				if (num > 0)
				{
					result = true;
				}
			}
			return result;
		}
	}
}
