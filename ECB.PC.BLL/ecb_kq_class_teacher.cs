using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ECB.PC.Model;
using YunEdu.DBUtility;

namespace ECB.PC.BLL
{
	// Token: 0x0200003E RID: 62
	public class ecb_kq_class_teacher
	{
		// Token: 0x06000349 RID: 841 RVA: 0x0002EF6C File Offset: 0x0002D16C
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_kq_class_teacher");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0002EFD0 File Offset: 0x0002D1D0
		public bool Add(ecb_kq_class_teacher model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_kq_class_teacher(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,UserId,SignTime,ClassId,SubjectCode,Status,IsSubstitute,ClassNum,Photo,PlaceId)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@UserId,@SignTime,@ClassId,@SubjectCode,@Status,@IsSubstitute,@ClassNum,@Photo,@PlaceId)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SignTime", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@IsSubstitute", SqlDbType.Int, 4),
				new SqlParameter("@Photo", SqlDbType.NVarChar, 255),
				new SqlParameter("@ClassNum", SqlDbType.Int, 4),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.UserId;
			array[4].Value = model.SignTime;
			array[5].Value = model.ClassId;
			array[6].Value = model.SubjectCode;
			array[7].Value = model.Status;
			array[8].Value = model.IsSubstitute;
			array[9].Value = model.Photo;
			array[10].Value = model.ClassNum;
			array[11].Value = model.PlaceId;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0002F1EC File Offset: 0x0002D3EC
		public bool Update(ecb_kq_class_teacher model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_kq_class_teacher set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("UserId=@UserId,");
			stringBuilder.Append("SignTime=@SignTime,");
			stringBuilder.Append("ClassId=@ClassId,");
			stringBuilder.Append("SubjectCode=@SubjectCode,");
			stringBuilder.Append("Status=@Status,");
			stringBuilder.Append("IsSubstitute=@IsSubstitute,");
			stringBuilder.Append("Photo=@Photo,");
			stringBuilder.Append("ClassNum=@ClassNum,");
			stringBuilder.Append("PlaceId=@PlaceId");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@UserId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SignTime", SqlDbType.DateTime),
				new SqlParameter("@ClassId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SubjectCode", SqlDbType.NVarChar, 2),
				new SqlParameter("@Status", SqlDbType.Int, 4),
				new SqlParameter("@IsSubstitute", SqlDbType.Int, 4),
				new SqlParameter("@ClassNum", SqlDbType.Int, 4),
				new SqlParameter("@Photo", SqlDbType.NVarChar, 255),
				new SqlParameter("@PlaceId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.UserId;
			array[3].Value = model.SignTime;
			array[4].Value = model.ClassId;
			array[5].Value = model.SubjectCode;
			array[6].Value = model.Status;
			array[7].Value = model.IsSubstitute;
			array[8].Value = model.ClassNum;
			array[9].Value = model.Photo;
			array[10].Value = model.PlaceId;
			array[11].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0002F478 File Offset: 0x0002D678
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_kq_class_teacher ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0002F4F0 File Offset: 0x0002D6F0
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_kq_class_teacher ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0002F548 File Offset: 0x0002D748
		public ecb_kq_class_teacher GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,UserId,SignTime,ClassId,SubjectCode,Status,IsSubstitute,ClassNum,Photo,PlaceId from ecb_kq_class_teacher ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_kq_class_teacher ecb_kq_class_teacher = new ecb_kq_class_teacher();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			bool flag = dataSet.Tables[0].Rows.Count > 0;
			ecb_kq_class_teacher result;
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

		// Token: 0x0600034F RID: 847 RVA: 0x0002F5F8 File Offset: 0x0002D7F8
		public ecb_kq_class_teacher DataRowToModel(DataRow row)
		{
			ecb_kq_class_teacher ecb_kq_class_teacher = new ecb_kq_class_teacher();
			bool flag = row != null;
			if (flag)
			{
				bool flag2 = row["Id"] != null && row["Id"].ToString() != "";
				if (flag2)
				{
					ecb_kq_class_teacher.Id = new Guid(row["Id"].ToString());
				}
				bool flag3 = row["ColumnId"] != null && row["ColumnId"].ToString() != "";
				if (flag3)
				{
					ecb_kq_class_teacher.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				bool flag4 = row["ColumnPath"] != null;
				if (flag4)
				{
					ecb_kq_class_teacher.ColumnPath = row["ColumnPath"].ToString();
				}
				bool flag5 = row["UserId"] != null && row["UserId"].ToString() != "";
				if (flag5)
				{
					ecb_kq_class_teacher.UserId = new Guid(row["UserId"].ToString());
				}
				bool flag6 = row["SignTime"] != null && row["SignTime"].ToString() != "";
				if (flag6)
				{
					ecb_kq_class_teacher.SignTime = new DateTime?(DateTime.Parse(row["SignTime"].ToString()));
				}
				bool flag7 = row["ClassId"] != null && row["ClassId"].ToString() != "";
				if (flag7)
				{
					ecb_kq_class_teacher.ClassId = new Guid(row["ClassId"].ToString());
				}
				bool flag8 = row["SubjectCode"] != null;
				if (flag8)
				{
					ecb_kq_class_teacher.SubjectCode = row["SubjectCode"].ToString();
				}
				bool flag9 = row["Status"] != null && row["Status"].ToString() != "";
				if (flag9)
				{
					ecb_kq_class_teacher.Status = int.Parse(row["Status"].ToString());
				}
				bool flag10 = row["IsSubstitute"] != null && row["IsSubstitute"].ToString() != "";
				if (flag10)
				{
					ecb_kq_class_teacher.IsSubstitute = int.Parse(row["IsSubstitute"].ToString());
				}
				bool flag11 = row["ClassNum"] != null && row["ClassNum"].ToString() != "";
				if (flag11)
				{
					ecb_kq_class_teacher.ClassNum = int.Parse(row["ClassNum"].ToString());
				}
				bool flag12 = row["Photo"] != null;
				if (flag12)
				{
					ecb_kq_class_teacher.Photo = row["Photo"].ToString();
				}
				bool flag13 = row["PlaceId"] != null && row["PlaceId"].ToString() != "";
				if (flag13)
				{
					ecb_kq_class_teacher.PlaceId = new Guid(row["PlaceId"].ToString());
				}
			}
			return ecb_kq_class_teacher;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0002F968 File Offset: 0x0002DB68
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,UserId,SignTime,ClassId,SubjectCode,Status,IsSubstitute,ClassNum,Photo,PlaceId ");
			stringBuilder.Append(" FROM ecb_kq_class_teacher ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0002F9CC File Offset: 0x0002DBCC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			bool flag = Top > 0;
			if (flag)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,UserId,SignTime,ClassId,SubjectCode,Status,IsSubstitute,ClassNum,Photo,PlaceId ");
			stringBuilder.Append(" FROM ecb_kq_class_teacher ");
			bool flag2 = strWhere.Trim() != "";
			if (flag2)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0002FA70 File Offset: 0x0002DC70
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_kq_class_teacher ");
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

		// Token: 0x06000353 RID: 851 RVA: 0x0002FAE0 File Offset: 0x0002DCE0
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
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_kq_class_teacher T ");
			bool flag2 = !string.IsNullOrEmpty(strWhere.Trim());
			if (flag2)
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0002FBAC File Offset: 0x0002DDAC
		public DataSet GetSubjectList(int columnId, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select cast(ClassNum as nvarchar) '节次' ,SUM(case when Status=1 then 1 else 0 end) '正常(人)', SUM(case when Status=2 then 1 else 0 end) '迟到(人)',SUM(case when Status=3 then 1 else 0 end) '缺勤(人)',CAST(Round(convert(float,SUM(case when Status=3 then 1 else 0 end))/convert(float,COUNT(Status))*100,2) as nvarchar)+'%' as '缺勤率'  from ecb_kq_class_teacher a  left join JC_TimetableConfig b on a.ClassNum=b.Number and b.TermID=(select Id from JC_TermInfos where SchoolColumnId=" + columnId.ToString() + " and IsCurrentTerm=1)");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" and b.Weekday=(select MIN(Weekday) from JC_TimetableConfig where TermID=b.TermID) group by a.ClassNum order by ClassNum");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0002FC24 File Offset: 0x0002DE24
		public DataSet GetTeaDetail(int columnId, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select c.UserId,CName '姓名',SUM(case when Status=2 then 1 else 0 end) '迟到(次)',SUM(case when Status=3 then 1 else 0 end) '缺勤(次)' from ecb_kq_class_teacher a left join JC_TimetableConfig b on a.ClassNum=b.Number and b.TermID=(select Id from JC_TermInfos where SchoolColumnId=" + columnId.ToString() + " and IsCurrentTerm=1) left join aspnet_Membership c on a.UserId=c.UserId");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" and b.Weekday=(select MIN(Weekday) from JC_TimetableConfig where TermID=b.TermID) group by c.UserId,CName order by CName");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0002FC9C File Offset: 0x0002DE9C
		public DataSet GetClassTeaDetail(int columnId, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  ClassId,ClassName '班级',CAST(Round(convert(float,SUM(case when Status=3 then 1 else 0 end))/convert(float,COUNT(Status))*100,2) as nvarchar)+'%' as '缺勤率'  from ecb_kq_class_teacher a left join JC_TimetableConfig b on a.ClassNum=b.Number and b.TermID=(select Id from JC_TermInfos where SchoolColumnId=" + columnId.ToString() + " and IsCurrentTerm=1) left join JC_ClassInfos d on a.ClassId=d.ID left join JC_GradeInfos e on d.GradeId=e.ID");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" and b.Weekday=(select MIN(Weekday) from JC_TimetableConfig where TermID=b.TermID) group by  ClassId,ClassName,e.OrderId,d.OrderId order by e.OrderId,d.OrderId");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0002FD14 File Offset: 0x0002DF14
		public DataSet GetKQSubjectDetail(int columnId, string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select a.UserId,CName,count(1) total from ecb_kq_class_teacher a left join JC_TimetableConfig b on a.ClassNum=b.Number and b.TermID=(select Id from JC_TermInfos where SchoolColumnId=" + columnId.ToString() + " and IsCurrentTerm=1) left join aspnet_Membership c on a.UserId=c.UserId ");
			bool flag = strWhere.Trim() != "";
			if (flag)
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" and b.Weekday=(select MIN(Weekday) from JC_TimetableConfig where TermID=b.TermID) group by a.UserId,CName order by total desc,CName");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
