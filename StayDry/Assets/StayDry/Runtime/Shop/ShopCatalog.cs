using System;
using System.Collections.Generic;
using StayDry.Equipment;
namespace StayDry.Shop
{
    public enum ShopProductType { Stock,Appearance }
    public sealed class ShopProduct
    {
        public string Id {get;}
        public string Title {get;}
        public string Effect {get;}
        public ShopProductType Type {get;}
        public BoostKind Boost {get;}
        public int Quantity {get;}
        public long Price {get;}
        public string AppearanceId {get;}
        internal ShopProduct(string id,string title,string effect,BoostKind boost,int price){Id=id;Title=title;Effect=effect;Boost=boost;Price=price;Quantity=1;Type=ShopProductType.Stock;}
        internal ShopProduct(string id,string title,string appearance,int price){Id=id;Title=title;AppearanceId=appearance;Price=price;Quantity=1;Type=ShopProductType.Appearance;Effect="Kalıcı şemsiye görünümü. Can ve koruma değişmez.";}
    }
    public static class ShopCatalog
    {
        private static readonly IReadOnlyList<ShopProduct> products=Array.AsReadOnly(new[]{
            new ShopProduct("stock_raincoat","Yağmurluk","Tek koşuluk stok · +50 başlangıç canı",BoostKind.Raincoat,25),
            new ShopProduct("stock_boots","Çizme","Tek koşuluk stok · +30 başlangıç canı",BoostKind.Boots,15),
            new ShopProduct("stock_hat","Şapka","Tek koşuluk stok · +20 başlangıç canı",BoostKind.Hat,10),
            new ShopProduct("look_default","Kırmızı şemsiye","default",0),
            new ShopProduct("look_mint","Sarı-beyaz şemsiye","mint_umbrella",60)
        });
        public static IReadOnlyList<ShopProduct> Products=>products;
        public static ShopProduct Find(string id){foreach(var p in products)if(p.Id==id)return p;return null;}
    }
}
