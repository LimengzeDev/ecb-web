using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x02000033 RID: 51
	public class ecb_SchoolVideo
	{
		// Token: 0x060002A7 RID: 679 RVA: 0x0002638C File Offset: 0x0002458C
		public bool Exists(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_SchoolVideo");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x000263F0 File Offset: 0x000245F0
		public bool Add(ecb_SchoolVideo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_SchoolVideo(");
			stringBuilder.Append("ID,ColumnId,ColumnPath,Name,Path,IsTop,CreateDate,CreateUserId,Sort,Type)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@ID,@ColumnId,@ColumnPath,@Name,@Path,@IsTop,@CreateDate,@CreateUserId,@Sort,@Type)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@Name", SqlDbType.NVarChar, 150),
				new SqlParameter("@Path", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsTop", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Sort", SqlDbType.Int, 4),
				new SqlParameter("@Type", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.Name;
			array[4].Value = model.Path;
			array[5].Value = model.IsTop;
			array[6].Value = model.CreateDate;
			array[7].Value = model.CreateUserId;
			array[8].Value = model.Sort;
			array[9].Value = model.Type;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x000265C4 File Offset: 0x000247C4
		public bool Update(ecb_SchoolVideo model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_SchoolVideo set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("Name=@Name,");
			stringBuilder.Append("Path=@Path,");
			stringBuilder.Append("IsTop=@IsTop,");
			stringBuilder.Append("CreateDate=@CreateDate,");
			stringBuilder.Append("CreateUserId=@CreateUserId,");
			stringBuilder.Append("Sort=@Sort,");
			stringBuilder.Append("Type=@Type");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 255),
				new SqlParameter("@Name", SqlDbType.NVarChar, 150),
				new SqlParameter("@Path", SqlDbType.NVarChar, 255),
				new SqlParameter("@IsTop", SqlDbType.Int, 4),
				new SqlParameter("@CreateDate", SqlDbType.DateTime),
				new SqlParameter("@CreateUserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Sort", SqlDbType.Int, 4),
				new SqlParameter("@Type", SqlDbType.Int, 4),
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.Name;
			array[3].Value = model.Path;
			array[4].Value = model.IsTop;
			array[5].Value = model.CreateDate;
			array[6].Value = model.CreateUserId;
			array[7].Value = model.Sort;
			array[8].Value = model.Type;
			array[9].Value = model.ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002AA RID: 682 RVA: 0x000267EC File Offset: 0x000249EC
		public bool Delete(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_SchoolVideo ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00026864 File Offset: 0x00024A64
		public bool DeleteList(string IDlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_SchoolVideo ");
			stringBuilder.Append(" where ID in (" + IDlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x000268BC File Offset: 0x00024ABC
		public ecb_SchoolVideo GetModel(Guid ID)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 ID,ColumnId,ColumnPath,Name,Path,IsTop,CreateDate,CreateUserId,Sort,Type from ecb_SchoolVideo ");
			stringBuilder.Append(" where ID=@ID ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ID", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = ID;
			ecb_SchoolVideo ecb_SchoolVideo = new ecb_SchoolVideo();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_SchoolVideo result;
			if (flag)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0002696C File Offset: 0x00024B6C
		public ecb_SchoolVideo DataRowToModel(DataRow row)
		{
			ecb_SchoolVideo ecb_SchoolVideo = new ecb_SchoolVideo();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["ID"] != null && row["ID"].ToString() != "";
				if (flag2)
				{
					ecb_SchoolVideo.ID = new Guid(row["ID"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_SchoolVideo.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_SchoolVideo.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["Name"] != null;
				if (flag5)
				{
					ecb_SchoolVideo.Name = row["Name"].ToString();
				}
				bool flag6 = row["Path"] != null;
				if (flag6)
				{
					ecb_SchoolVideo.Path = row["Path"].ToString();
				}
				bool flag7 = row["IsTop"] != null && row["IsTop"].ToString() != "";
				if (flag7)
				{
					ecb_SchoolVideo.IsTop = int.Parse(row["IsTop"].ToString());
				}
				bool flag8 = row["CreateDate"] != null && row["CreateDate"].ToString() != "";
				if (flag8)
				{
					ecb_SchoolVideo.CreateDate = DateTime.Parse(row["CreateDate"].ToString());
				}
				bool flag9 = row["CreateUserId"] != null && row["CreateUserId"].ToString() != "";
				if (flag9)
				{
					ecb_SchoolVideo.CreateUserId = new Guid(row["CreateUserId"].ToString());
				}
				bool flag10 = row["Sort"] != null && row["Sort"].ToString() != "";
				if (flag10)
				{
					ecb_SchoolVideo.Sort = new int?(int.Parse(row["Sort"].ToString()));
				}
				bool flag11 = row["Type"] != null && row["Type"].ToString() != "";
				if (flag11)
				{
					ecb_SchoolVideo.Type = new int?(int.Parse(row["Type"].ToString()));
				}
			}
			return ecb_SchoolVideo;
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00026C44 File Offset: 0x00024E44
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ID,ColumnId,ColumnPath,Name,Path,IsTop,CreateDate,CreateUserId,Sort,Type ");
			stringBuilder.Append(" FROM ecb_SchoolVideo ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00026CA8 File Offset: 0x00024EA8
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" ID,ColumnId,ColumnPath,Name,Path,IsTop,CreateDate,CreateUserId,Sort,Type ");
			stringBuilder.Append(" FROM ecb_SchoolVideo ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00026D4C File Offset: 0x00024F4C
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_SchoolVideo ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			bool flag2 = single == null;
			int result;
			if (flag2)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00026DBC File Offset: 0x00024FBC
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			bool flag = !string.IsNullOrEmpty(orderby.Trim());
			if (flag)
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.ID desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_SchoolVideo T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
