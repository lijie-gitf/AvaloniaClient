using Newtonsoft.Json.Linq;
using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Sqlsugar.Abstract
{
    /// <summary>
    /// 领域模型实体抽象类
    /// </summary>
    public abstract class Entity : IEntity
    {
        
        /// <summary>
        /// 抽象方法，获取实体唯一标识
        /// </summary>
        /// <returns></returns>
        public abstract object[] GetKeys();
    }

    public class Entity<TKey> : Entity, IEntity<TKey>
    {
        public Entity()
        {
            if (typeof(TKey) == typeof(long))
            {
                Id = (TKey)Convert.ChangeType(SnowFlakeSingle.Instance.NextId(), typeof(TKey));//为long时自动通过雪花算法获取id
            }
         
        }
        /// <summary>
        /// hascode值
        /// </summary>
        int? _requestedHashCode;
        /// <summary>
        /// 唯一标识，主键
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]//通过雪花算法自动赋值
        public virtual TKey Id { get; private set; }

        public virtual void SetId(TKey id)
        {
            this.Id = id;
        }

        /// <summary>
        /// 获取主键
        /// </summary>
        /// <returns></returns>
        public override object[] GetKeys()
        {
            return new object[] { Id };
        }
        /// <summary>
        /// 重写equals
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public override bool Equals(object? obj)
        {

            if (obj == null || !(obj is Entity<TKey>))
            {
                return false;
            }
            //比较引用地址，如果引用地址相等，则为同一个对象，返回true
            if (Object.ReferenceEquals(this, obj))
            {
                return true;
            }
            //比较类型是否相等
            if (this.GetType() != obj.GetType())
            {
                return false;
            }
            Entity<TKey> item = obj as Entity<TKey>;
            if (this.IsTransient() || item.IsTransient())
            {
                return false;
            }
            else
            {
                return item.Id == null ? false : this.Id.Equals(item.Id);
            }


        }

        /// <summary>
        /// 重写gethascode
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            if (!this.IsTransient())
            {
                if (!_requestedHashCode.HasValue)
                {

                    //之所以使用 31， 是因为他是一个奇素数。如果乘数是偶数，并且乘法溢出的话，信息就会丢失，因为与2相乘等价于移位运算（低位补0）
                    _requestedHashCode = this.Id == null ? 0 : this.Id.GetHashCode() ^ 31;
                }
                return _requestedHashCode.Value;
            }
            else
            {
                return base.GetHashCode();
            }
        }

        /// <summary>
        /// 对象是否是全新创建的，未持久化的
        /// </summary>
        /// <returns></returns>
        private bool IsTransient()
        {
            //EqualityComparer比较泛型类，减少了装箱操作
            return EqualityComparer<TKey>.Default.Equals(Id, default);
        }



        //重写==运算符
        public static bool operator ==(Entity<TKey> left, Entity<TKey> right)
        {
            if (Object.Equals(left, null))
            {
                return (Object.Equals(right, null) ? true : false);
            }
            else
            {
                return left.Equals(right);
            }
        }
        public static bool operator !=(Entity<TKey> left, Entity<TKey> right)
        {
            return !(left == right);
        }
    }
}
