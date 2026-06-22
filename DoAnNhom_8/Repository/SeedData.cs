using DoAnNhom_8.Data;
using DoAnNhom_8.Models;

using Microsoft.EntityFrameworkCore;

namespace DoAnNhom_8.Repository
{
    public class SeedData
    {
        public static void SeedingData(ApplicationDbContext context)
        {
            context.Database.Migrate();

            var brands = new[]
            {
                new BrandModel { Name = "Nike", Slug = "nike", Description = "Thương hiệu giày và dụng cụ bóng đá hàng đầu", Status = 1 },
                new BrandModel { Name = "Adidas", Slug = "adidas", Description = "Thương hiệu bóng đá chính hãng từ Đức", Status = 1 },
                new BrandModel { Name = "Puma", Slug = "puma", Description = "Thương hiệu giày đá bóng và trang phục sân cỏ", Status = 1 }
            };

            foreach (var brand in brands)
            {
                var existing = context.Brands.FirstOrDefault(b => b.Slug == brand.Slug);
                if (existing == null) context.Brands.Add(brand);
                // KHÔNG ghi đè dữ liệu cũ
            }
            context.SaveChanges();

            var categories = new[]
            {
                new CategoryModel { Name = "Giày Đá Bóng", Slug = "giay-the-thao", Description = "Giày đá bóng sân cỏ nhân tạo và sân tự nhiên", Status = 1 },
                new CategoryModel { Name = "Áo Đấu Bóng Đá", Slug = "trang-phuc-the-thao", Description = "Áo đấu, quần short và bộ quần áo bóng đá", Status = 1 },
                new CategoryModel { Name = "Bóng Đá", Slug = "dung-cu-the-thao", Description = "Bóng đá size 3, 4, 5 chính hãng", Status = 1 },
                new CategoryModel { Name = "Phụ Kiện Bóng Đá", Slug = "phu-kien-the-thao", Description = "Tất, găng thủ môn, balo và phụ kiện sân cỏ", Status = 1 }
            };

            foreach (var category in categories)
            {
                var existing = context.Categories.FirstOrDefault(c => c.Slug == category.Slug);
                if (existing == null) context.Categories.Add(category);
                // KHÔNG ghi đè dữ liệu cũ
            }
            context.SaveChanges();

            var nike = context.Brands.First(b => b.Slug == "nike");
            var adidas = context.Brands.First(b => b.Slug == "adidas");
            var puma = context.Brands.First(b => b.Slug == "puma");

            var giay = context.Categories.First(c => c.Slug == "giay-the-thao");
            var trangPhuc = context.Categories.First(c => c.Slug == "trang-phuc-the-thao");
            var bong = context.Categories.First(c => c.Slug == "dung-cu-the-thao");
            var phuKien = context.Categories.First(c => c.Slug == "phu-kien-the-thao");

            var products = new[]
            {
                // Giày đá bóng (10 sản phẩm)
                new ProductModel { Name = "Giày Bóng Đá Nike Mercurial Vapor 15 Elite FG", Slug = "giay-nike-mercurial-vapor-15-elite-fg", Description = "<p>Dòng giày đá bóng cao cấp nhất của Nike dành cho sân cỏ tự nhiên. Thiết kế mỏng nhẹ, tối ưu hóa khả năng bứt tốc và dứt điểm nhanh nhạy.</p>", Image = "nike-mercurial-vapor-15.jpg", CategoryId = giay.Id, BrandId = nike.Id, Price = 6490000, OldPrice = 6990000, Quantity = 15, Size = "42", IsFeatured = true, IsNew = true },
                new ProductModel { Name = "Giày Bóng Đá Adidas Predator Elite FG", Slug = "giay-adidas-predator-elite-fg", Description = "<p>Giày đá bóng kiểm soát bóng tốt nhất thế giới, thiết kế vân nổi Strikezone bằng cao su cao cấp giúp chuyền bóng và sút xoáy chuẩn xác.</p>", Image = "adidas-predator-elite.jpg", CategoryId = giay.Id, BrandId = adidas.Id, Price = 6290000, OldPrice = 6790000, Quantity = 12, Size = "43", IsFeatured = true, IsNew = true },
                new ProductModel { Name = "Giày Bóng Đá Puma Future 7 Ultimate FG-AG", Slug = "giay-puma-future-7-ultimate-fg-ag", Description = "<p>Dòng giày của Neymar Jr, thiết kế cổ chun FUZIONFIT360 co giãn linh hoạt tuyệt đối, hỗ trợ xoay trở trong không gian hẹp.</p>", Image = "puma-future-7-ultimate.jpg", CategoryId = giay.Id, BrandId = puma.Id, Price = 5690000, OldPrice = 6190000, Quantity = 10, Size = "41", IsFeatured = true },
                new ProductModel { Name = "Giày Bóng Đá Nike Phantom GX II Elite FG", Slug = "giay-nike-phantom-gx-ii-elite-fg", Description = "<p>Giày kiểm soát bóng và dứt điểm chuẩn xác với công nghệ sợi dệt Gripknit phủ bề mặt độc quyền của Nike.</p>", Image = "nike-phantom-gx-ii.jpg", CategoryId = giay.Id, BrandId = nike.Id, Price = 6390000, OldPrice = 6890000, Quantity = 8, Size = "42", IsNew = true },
                new ProductModel { Name = "Giày Bóng Đá Adidas F50 Elite FG", Slug = "giay-adidas-f50-elite-fg", Description = "<p>Sự trở lại của huyền thoại tốc độ F50, trọng lượng siêu nhẹ, đế ngoài Sprintframe thế hệ mới hỗ trợ bứt tốc cực tốt.</p>", Image = "adidas-f50-elite.jpg", CategoryId = giay.Id, BrandId = adidas.Id, Price = 6490000, OldPrice = 6990000, Quantity = 14, Size = "40", IsNew = true },
                new ProductModel { Name = "Giày Bóng Đá Puma Ultra Ultimate FG-AG", Slug = "giay-puma-ultra-ultimate-fg-ag", Description = "<p>Giày đá bóng siêu nhẹ của Puma, tối ưu hóa trọng lượng với sợi dệt Ultraweave cực mỏng, tăng tốc độ tối đa.</p>", Image = "puma-ultra-ultimate.jpg", CategoryId = giay.Id, BrandId = puma.Id, Price = 5490000, OldPrice = 5990000, Quantity = 7, Size = "41", IsClearance = true },
                new ProductModel { Name = "Giày Bóng Đá Nike Tiempo Legend 10 Elite FG", Slug = "giay-nike-tiempo-legend-10-elite-fg", Description = "<p>Công nghệ da bê nhân tạo FlyTouch Plus cao cấp cực êm chân, kiểm soát bóng tối ưu, thích hợp cho tiền vệ kiến thiết.</p>", Image = "nike-tiempo-legend-10.jpg", CategoryId = giay.Id, BrandId = nike.Id, Price = 5990000, OldPrice = 6490000, Quantity = 11, Size = "43" },
                new ProductModel { Name = "Giày Bóng Đá Adidas Copa Pure 2 Elite FG", Slug = "giay-adidas-copa-pure-2-elite-fg", Description = "<p>Thiết kế da bê Fusionskin êm ái cổ điển kết hợp công nghệ hiện đại mang lại cảm giác chạm bóng tinh tế và vừa vặn nhất.</p>", Image = "adidas-copa-pure-2.jpg", CategoryId = giay.Id, BrandId = adidas.Id, Price = 5890000, OldPrice = 6390000, Quantity = 9, Size = "42", IsClearance = true },
                new ProductModel { Name = "Giày Bóng Đá Nike Mercurial Vapor 15 Academy TF", Slug = "giay-nike-mercurial-vapor-15-academy-tf", Description = "<p>Phân khúc phổ thông cực hot cho sân cỏ nhân tạo Việt Nam, trang bị đệm khí Zoom Air êm ái giảm phản lực.</p>", Image = "nike-mercurial-vapor-15-tf.jpg", CategoryId = giay.Id, BrandId = nike.Id, Price = 1890000, OldPrice = 2190000, Quantity = 25, Size = "42", IsFeatured = true },
                new ProductModel { Name = "Giày Bóng Đá Puma King Ultimate FG-AG", Slug = "giay-puma-king-ultimate-fg-ag", Description = "<p>Sự tái sinh của dòng Puma King huyền thoại bằng chất liệu K-Better cao cấp hoàn toàn mới, thân thiện với môi trường.</p>", Image = "puma-king-ultimate.jpg", CategoryId = giay.Id, BrandId = puma.Id, Price = 4990000, OldPrice = 5490000, Quantity = 5, Size = "41" },

                // Áo đấu (10 sản phẩm)
                new ProductModel { Name = "Áo Đấu Real Madrid Sân Nhà 2024/25", Slug = "ao-dau-real-madrid-san-nha-2024-25", Description = "<p>Áo đấu sân nhà chính thức của Real Madrid 24/25, logo câu lạc bộ thêu sắc nét, chất liệu vải AEROREADY thấm hút tốt.</p>", Image = "real-madrid-jersey-2425.jpg", CategoryId = trangPhuc.Id, BrandId = adidas.Id, Price = 1950000, OldPrice = 2200000, Quantity = 30, Size = "L", IsFeatured = true, IsNew = true },
                new ProductModel { Name = "Áo Đấu Manchester United Sân Nhà 2024/25", Slug = "ao-dau-manchester-united-san-nha-2024-25", Description = "<p>Áo đấu sân nhà Quỷ Đỏ Manchester United 24/25 sắc đỏ rực rỡ truyền thống, chất liệu thoáng khí cao cấp.</p>", Image = "manchester-united-jersey-2425.jpg", CategoryId = trangPhuc.Id, BrandId = adidas.Id, Price = 1950000, OldPrice = 2200000, Quantity = 28, Size = "M", IsFeatured = true, IsNew = true },
                new ProductModel { Name = "Áo Đấu Arsenal Sân Nhà 2024/25", Slug = "ao-dau-arsenal-san-nha-2024-25", Description = "<p>Thiết kế Pháo Thủ Arsenal 24/25 cổ điển với logo khẩu pháo thêu tinh xảo thay cho logo CLB truyền thống.</p>", Image = "arsenal-jersey-2425.jpg", CategoryId = trangPhuc.Id, BrandId = adidas.Id, Price = 1950000, OldPrice = 2200000, Quantity = 20, Size = "L", IsNew = true },
                new ProductModel { Name = "Áo Đấu Manchester City Sân Nhà 2024/25", Slug = "ao-dau-manchester-city-san-nha-2024-25", Description = "<p>Màu xanh sky blue truyền thống của nửa xanh thành Manchester, thiết kế cổ áo dệt mã vùng 0161 cực độc đáo.</p>", Image = "manchester-city-jersey-2425.jpg", CategoryId = trangPhuc.Id, BrandId = puma.Id, Price = 1890000, OldPrice = 2100000, Quantity = 22, Size = "L" },
                new ProductModel { Name = "Áo Đấu Chelsea Sân Nhà 2024/25", Slug = "ao-dau-chelsea-san-nha-2024-25", Description = "<p>Giao diện ngọn lửa xanh dương cách điệu đầy cá tính của The Blues Chelsea 24/25, logo silicon cao cấp.</p>", Image = "chelsea-jersey-2425.jpg", CategoryId = trangPhuc.Id, BrandId = nike.Id, Price = 1990000, OldPrice = 2300000, Quantity = 18, Size = "M" },
                new ProductModel { Name = "Áo Đấu Liverpool Sân Nhà 2024/25", Slug = "ao-dau-liverpool-san-nha-2024-25", Description = "<p>Thiết kế cổ bẻ sọc vàng đỏ nổi bật lấy cảm hứng từ mùa giải Rome 1984 lịch sử, chất vải Dri-FIT siêu nhẹ.</p>", Image = "liverpool-jersey-2425.jpg", CategoryId = trangPhuc.Id, BrandId = nike.Id, Price = 1990000, OldPrice = 2300000, Quantity = 15, Size = "L" },
                new ProductModel { Name = "Áo Đấu Barcelona Sân Nhà 2024/25", Slug = "ao-dau-barcelona-san-nha-2024-25", Description = "<p>Phiên bản đặc biệt kỉ niệm 125 năm thành lập CLB Barca với hai nửa màu xanh đỏ đặc trưng, phom ôm vừa vặn.</p>", Image = "barcelona-jersey-2425.jpg", CategoryId = trangPhuc.Id, BrandId = nike.Id, Price = 1990000, OldPrice = 2300000, Quantity = 25, Size = "XL", IsClearance = true },
                new ProductModel { Name = "Áo Đấu Bayern Munich Sân Nhà 2024/25", Slug = "ao-dau-bayern-munich-san-nha-2024-25", Description = "<p>Áo đấu Hùm Xám xứ Bavaria 24/25 với sắc đỏ chủ đạo kết hợp các họa tiết 3 sọc chìm thể hiện phong thái nhà vô địch.</p>", Image = "bayern-munich-jersey-2425.jpg", CategoryId = trangPhuc.Id, BrandId = adidas.Id, Price = 1950000, OldPrice = 2200000, Quantity = 14, Size = "L", IsClearance = true },
                new ProductModel { Name = "Áo Đấu Đội Tuyển Việt Nam Sân Nhà 2024", Slug = "ao-dau-doi-tuyen-viet-nam-san-nha-2024", Description = "<p>Áo đấu cờ đỏ sao vàng tự hào của đội tuyển quốc gia Việt Nam mùa giải 2024, chất liệu thấm hút mồ hôi nhanh.</p>", Image = "vietnam-jersey-2024.jpg", CategoryId = trangPhuc.Id, BrandId = puma.Id, Price = 890000, OldPrice = 990000, Quantity = 35, Size = "L", IsFeatured = true },
                new ProductModel { Name = "Áo Đấu Đội Tuyển Argentina Copa America 2024", Slug = "ao-dau-doi-tuyen-argentina-copa-2024", Description = "<p>Áo đấu sọc xanh trắng huyền thoại của nhà ĐKVĐ thế giới tham dự Copa America 2024, có huy hiệu vô địch thế giới vàng thêu ngực.</p>", Image = "argentina-jersey-copa2024.jpg", CategoryId = trangPhuc.Id, BrandId = adidas.Id, Price = 1950000, OldPrice = 2200000, Quantity = 40, Size = "M", IsFeatured = true },

                // Bóng đá (10 sản phẩm)
                new ProductModel { Name = "Quả Bóng Đá Nike Flight Premier League 2024", Slug = "qua-bong-da-nike-flight-premier-league-2024", Description = "<p>Bóng thi đấu chính thức Ngoại Hạng Anh 24/25, trang bị công nghệ khí động học Aerowsculpt cho đường bay cực chuẩn.</p>", Image = "nike-flight-pl.jpg", CategoryId = bong.Id, BrandId = nike.Id, Price = 3990000, OldPrice = 4500000, Quantity = 15, Size = "5", IsFeatured = true, IsNew = true },
                new ProductModel { Name = "Quả Bóng Đá Adidas Euro 2024 Fussballliebe Pro", Slug = "qua-bong-da-adidas-euro-2024-fussballliebe-pro", Description = "<p>Bóng thi đấu chính thức VCK Euro 2024, thiết kế các mảng màu nhiệt huyết, bề mặt dập nổi tăng độ ma sát.</p>", Image = "adidas-euro-2024-fussballliebe.jpg", CategoryId = bong.Id, BrandId = adidas.Id, Price = 3890000, OldPrice = 4300000, Quantity = 12, Size = "5", IsFeatured = true, IsNew = true },
                new ProductModel { Name = "Quả Bóng Đá Adidas Champions League League 24/25", Slug = "qua-bong-da-adidas-champions-league-league-2024-25", Description = "<p>Bóng tập luyện và thi đấu chuẩn Cup C1 châu Âu mùa 24/25 với họa tiết các ngôi sao đặc trưng đan xen.</p>", Image = "adidas-ucl-2425.jpg", CategoryId = bong.Id, BrandId = adidas.Id, Price = 990000, OldPrice = 1200000, Quantity = 30, Size = "5", IsNew = true },
                new ProductModel { Name = "Quả Bóng Đá Puma Orbita Serie A 2024/25", Slug = "qua-bong-da-puma-orbita-serie-a-2024-25", Description = "<p>Bóng thi đấu chính thức của giải Serie A mùa 24/25, chất liệu da PU cao cấp không thấm nước.</p>", Image = "puma-orbita-serie-a.jpg", CategoryId = bong.Id, BrandId = puma.Id, Price = 3490000, OldPrice = 3900000, Quantity = 10, Size = "5" },
                new ProductModel { Name = "Quả Bóng Đá Động Lực UHV 2.07 Đạt Chuẩn FIFA", Slug = "qua-bong-da-dong-luc-uhv-2-07", Description = "<p>Bóng thi đấu chính thức tại các giải quốc gia Việt Nam (V-League), đạt tiêu chuẩn cao nhất FIFA Quality Pro.</p>", Image = "dong-luc-uhv-207.jpg", CategoryId = bong.Id, BrandId = nike.Id, Price = 1450000, OldPrice = 1600000, Quantity = 25, Size = "5", IsFeatured = true },
                new ProductModel { Name = "Quả Bóng Đá Nike Strike Team Lextra", Slug = "qua-bong-da-nike-strike-team-lextra", Description = "<p>Dòng bóng tập luyện cao cấp của Nike, phom bóng tròn đều bền bỉ giúp người chơi khống chế tốt.</p>", Image = "nike-strike-team.jpg", CategoryId = bong.Id, BrandId = nike.Id, Price = 650000, OldPrice = 800000, Quantity = 40, Size = "4" },
                new ProductModel { Name = "Quả Bóng Đá Adidas Tiro League", Slug = "qua-bong-da-adidas-tiro-league", Description = "<p>Quả bóng đá Tiro chuyên dùng cho tập luyện câu lạc bộ, cấu trúc dán nhiệt liền mạch không đường may.</p>", Image = "adidas-tiro-league-ball.jpg", CategoryId = bong.Id, BrandId = adidas.Id, Price = 750000, OldPrice = 900000, Quantity = 22, Size = "5", IsClearance = true },
                new ProductModel { Name = "Quả Bóng Đá Puma Teamfinal 21.6", Slug = "qua-bong-da-puma-teamfinal-21-6", Description = "<p>Bóng tập luyện giá cả phải chăng của Puma, ruột bóng giữ hơi tốt, cảm giác chạm bóng êm ái.</p>", Image = "puma-teamfinal.jpg", CategoryId = bong.Id, BrandId = puma.Id, Price = 490000, OldPrice = 600000, Quantity = 18, Size = "5", IsClearance = true },
                new ProductModel { Name = "Quả Bóng Đá Nike Academy Team", Slug = "qua-bong-da-nike-academy-team", Description = "<p>Bóng đá tập luyện chuẩn học viện Nike, các rãnh đúc cải tiến hỗ trợ điều hướng bóng ổn định.</p>", Image = "nike-academy-team-ball.jpg", CategoryId = bong.Id, BrandId = nike.Id, Price = 850000, OldPrice = 1000000, Quantity = 20, Size = "5" },
                new ProductModel { Name = "Quả Bóng Đá Động Lực Galaxy UHV 2.05", Slug = "qua-bong-da-dong-luc-galaxy-uhv-2-05", Description = "<p>Lựa chọn bóng đá phủi quốc dân tại các sân cỏ nhân tạo Việt Nam nhờ độ nảy vừa phải và cực bền.</p>", Image = "dong-luc-galaxy-uhv-205.jpg", CategoryId = bong.Id, BrandId = nike.Id, Price = 690000, OldPrice = 800000, Quantity = 35, Size = "4" },

                // Phụ kiện (10 sản phẩm)
                new ProductModel { Name = "Găng Tay Thủ Môn Adidas Predator Pro", Slug = "gang-tay-thu-mon-adidas-predator-pro", Description = "<p>Găng tay thủ môn không dây cuốn hiện đại, trang bị gai Demonskin đấm bóng mạnh mẽ, mút cao su URg 2.0 bám dính bóng tuyệt đối.</p>", Image = "adidas-predator-gloves.jpg", CategoryId = phuKien.Id, BrandId = adidas.Id, Price = 2890000, OldPrice = 3200000, Quantity = 8, Size = "9", IsFeatured = true, IsNew = true },
                new ProductModel { Name = "Găng Tay Thủ Môn Nike Vapor Grip 3", Slug = "gang-tay-thu-mon-nike-vapor-grip-3", Description = "<p>Găng tay thủ môn đỉnh cao của Nike dùng công nghệ Vapor Grip ôm sát ngón cái, ngón trỏ và ngón út, tăng diện tích tiếp xúc bóng.</p>", Image = "nike-vapor-grip-3-gloves.jpg", CategoryId = phuKien.Id, BrandId = nike.Id, Price = 2690000, OldPrice = 2990000, Quantity = 6, Size = "9", IsNew = true },
                new ProductModel { Name = "Bọc Ống Đồng Nike Mercurial Lite Guard", Slug = "boc-ong-dong-nike-mercurial-lite-guard", Description = "<p>Bọc ống chân siêu nhẹ và cứng cáp bảo vệ xương cẳng chân hiệu quả khỏi các pha vào bóng thô bạo.</p>", Image = "nike-mercurial-lite-guards.jpg", CategoryId = phuKien.Id, BrandId = nike.Id, Price = 550000, OldPrice = 650000, Quantity = 20, Size = "M", IsFeatured = true },
                new ProductModel { Name = "Bọc Ống Đồng Adidas Predator League", Slug = "boc-ong-dong-adidas-predator-league", Description = "<p>Bảo vệ ống đồng thiết kế thon gọn, kết hợp lớp lót nỉ EVA êm ái hấp thụ xung lực khi va chạm cực tốt.</p>", Image = "adidas-predator-league-guards.jpg", CategoryId = phuKien.Id, BrandId = adidas.Id, Price = 490000, OldPrice = 590000, Quantity = 15, Size = "M" },
                new ProductModel { Name = "Tất Chống Trượt Fox 40 Cao Cấp", Slug = "tat-chong-truot-fox-40-cao-cap", Description = "<p>Tất dệt dày dặn trang bị các hạt chống trượt silicon giúp bàn chân bám chắc vào lót giày, hạn chế phồng rộp chân khi bứt tốc.</p>", Image = "tat-chong-truot-fox40.jpg", CategoryId = phuKien.Id, BrandId = nike.Id, Price = 150000, OldPrice = 190000, Quantity = 50, Size = "Free", IsFeatured = true },
                new ProductModel { Name = "Balo Thể Thao Nike Academy Team", Slug = "balo-the-thao-nike-academy-team", Description = "<p>Balo đựng đồ bóng đá chuyên nghiệp có ngăn đựng giày dơ riêng biệt bên dưới và ngăn để bóng phía trước tiện lợi.</p>", Image = "nike-academy-backpack.jpg", CategoryId = phuKien.Id, BrandId = nike.Id, Price = 950000, OldPrice = 1100000, Quantity = 12, Size = "Free" },
                new ProductModel { Name = "Balo Thể Thao Adidas Tiro League", Slug = "balo-the-thao-adidas-tiro-league", Description = "<p>Balo 3 sọc thể thao phong cách, vải chống thấm nước bền bỉ, thích hợp đi tập đá bóng lẫn đi học đi chơi.</p>", Image = "adidas-tiro-backpack.jpg", CategoryId = phuKien.Id, BrandId = adidas.Id, Price = 890000, OldPrice = 1050000, Quantity = 14, Size = "Free", IsClearance = true },
                new ProductModel { Name = "Băng Cổ Tay Thể Thao Adidas Wristband", Slug = "bang-co-tay-the-thao-adidas-wristband", Description = "<p>Băng cổ tay co giãn thấm mồ hôi hiệu quả, ngăn mồ hôi chảy xuống bàn tay gây trơn trượt.</p>", Image = "adidas-wristband.jpg", CategoryId = phuKien.Id, BrandId = adidas.Id, Price = 180000, OldPrice = 220000, Quantity = 30, Size = "Free" },
                new ProductModel { Name = "Băng Quấn Bảo Vệ Cổ Chân Thể Thao", Slug = "bang-quan-bao-ve-co-chan-the-thao", Description = "<p>Băng thun quấn cổ chân chuyên dụng giúp bảo vệ mắt cá, hạn chế chấn thương lật sơ mi khi chơi bóng cường độ cao.</p>", Image = "bang-quan-co-chan.jpg", CategoryId = phuKien.Id, BrandId = puma.Id, Price = 120000, OldPrice = 150000, Quantity = 40, Size = "Free" },
                new ProductModel { Name = "Bình Nước Thể Thao Nike HyperFuel 24oz", Slug = "binh-nuoc-the-thao-nike-hyperfuel-700ml", Description = "<p>Bình đựng nước thể thao dung tích 700ml cao cấp, vòi hút chống sặc và cơ chế bóp nhẹ để uống nước nhanh chóng.</p>", Image = "nike-hyperfuel-bottle.jpg", CategoryId = phuKien.Id, BrandId = nike.Id, Price = 390000, OldPrice = 490000, Quantity = 25, Size = "Free", IsClearance = true }
            };

            var footballSlugs = products.Select(p => p.Slug).ToHashSet();

            foreach (var product in products)
            {
                // Kiểm tra theo tên (không phân biệt hoa/thường) để tránh tạo duplicate khi slug thay đổi
                var existingByName = context.Products.FirstOrDefault(p => p.Name.ToLower() == product.Name.ToLower() && !p.IsDeleted);
                var existingBySlug = context.Products.FirstOrDefault(p => p.Slug == product.Slug && !p.IsDeleted);
                if (existingByName == null && existingBySlug == null) 
                {
                    context.Products.Add(product);
                }
                // KHÔNG ghi đè dữ liệu cũ (else { ... }) để tránh làm mất ảnh và thông tin người dùng đã chỉnh sửa
            }

            // Xóa phần IsDeleted = true cho những sản phẩm không có trong danh sách seed
            // để bảo vệ dữ liệu người dùng tự thêm
            
            context.SaveChanges();

            // Seed Posts if empty
            if (!context.Posts.Any())
            {
                var webRootPath = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "wwwroot");
                var postsDir = System.IO.Path.Combine(webRootPath, "media", "posts");
                if (!System.IO.Directory.Exists(postsDir))
                {
                    System.IO.Directory.CreateDirectory(postsDir);
                }

                // Helper to copy post image
                System.Action<string, string> copyImage = (srcSubDir, imgName) =>
                {
                    var srcPath = System.IO.Path.Combine(webRootPath, srcSubDir, imgName);
                    var destPath = System.IO.Path.Combine(postsDir, imgName);
                    if (System.IO.File.Exists(srcPath) && !System.IO.File.Exists(destPath))
                    {
                        System.IO.File.Copy(srcPath, destPath);
                    }
                };

                copyImage("media/products", "giay-da-bong-nike.jpg");
                copyImage("media/products", "nike-ball.jpg");
                copyImage("media/products", "real-madrid-jersey.jpg");
                copyImage("media/products", "giay-da-bong-adidas.jpg");
                copyImage("media/products", "quan-short-bong-da.jpg");
                copyImage("images", "blog-phu-kien.jpg");

                var posts = new[]
                {
                    new PostModel
                    {
                        Title = "Giày TF, AG hay FG: Chọn Đế Nào Cho Sân Bạn Đá?",
                        Summary = "Sân cỏ nhân tạo (TF/AG) cần đế nhiều đinh ngắn để phân tán lực, tránh chấn thương mắt cá. Sân cỏ tự nhiên khô (FG) dùng đinh cao hơn để bám đất. Đá sân cứng trong nhà thì chọn đế IC (đế phẳng).",
                        Content = "<p>Sân cỏ nhân tạo (TF/AG) cần đế nhiều đinh ngắn để phân tán lực, tránh chấn thương mắt cá. Sân cỏ tự nhiên khô (FG) dùng đinh cao hơn để bám đất. Đá sân cứng trong nhà thì chọn đế IC (đế phẳng).</p><p>Mua sai loại đế dễ trượt hoặc làm hỏng mặt sân — hãy xem loại sân bạn đá thường xuyên trước khi chọn giày.</p>",
                        Image = "giay-da-bong-nike.jpg",
                        CreatedAt = new System.DateTime(2026, 6, 12),
                        IsActive = true
                    },
                    new PostModel
                    {
                        Title = "Size 3, 4 Hay 5? Bảng Chọn Bóng Đá Theo FIFA",
                        Summary = "Theo tiêu chuẩn FIFA: size 3 cho trẻ dưới 8 tuổi; size 4 cho U9–U14; size 5 cho từ 15 tuổi trở lên và thi đấu chính thức. Chọn bóng đúng size giúp kỹ thuật chuyền, sút và kiểm soát bóng phát triển đúng cách.",
                        Content = "<p>Theo tiêu chuẩn FIFA: size 3 (chu vi ~58–60 cm) cho trẻ dưới 8 tuổi; size 4 (~63–66 cm) cho U9–U14; size 5 (~68–70 cm) cho từ 15 tuổi trở lên và thi đấu chính thức. Bóng thi đấu thường nặng 410–450g khi khô.</p><p>Chọn bóng đúng size giúp kỹ thuật chuyền, sút và kiểm soát bóng phát triển đúng cách.</p>",
                        Image = "nike-ball.jpg",
                        CreatedAt = new System.DateTime(2026, 6, 8),
                        IsActive = true
                    },
                    new PostModel
                    {
                        Title = "Phân Biệt Áo Đấu Player Version Và Fan Version",
                        Summary = "Áo Player (phiên bản cầu thủ) dùng vải nhẹ, ôm sát, thoáng hơn — phù hợp thi đấu. Áo Fan (phiên bản cổ động viên) thoải mái hơn, form rộng hơn, giá thấp hơn. Áo chính hãng có logo CLB và nhà sản xuất thêu/in rõ nét.",
                        Content = "<p>Áo Player (phiên bản cầu thủ) dùng vải nhẹ, ôm sát, thoáng hơn — phù hợp thi đấu. Áo Fan (phiên bản cổ động viên) thoải mái hơn, form rộng hơn, giá thấp hơn.</p><p>Kiểm tra tem hologram, mã QR, chất vải và đường may: áo chính hãng có logo CLB và nhà sản xuất thêu/in rõ nét, không lem màu khi giặt nhẹ.</p>",
                        Image = "real-madrid-jersey.jpg",
                        CreatedAt = new System.DateTime(2026, 6, 1),
                        IsActive = true
                    },
                    new PostModel
                    {
                        Title = "5 Bước Bảo Quản Giày Đá Bóng Sau Mỗi Trận",
                        Summary = "1) Tháo giày bằng tay. 2) Loại bỏ bùn bằng bàn chải khô. 3) Lau sạch bằng khăn ẩm. 4) Tháo tất và để giày nơi thoáng. 5) Kiểm tra đinh đế, thay nếu mòn. Giày đá bóng thường dùng được 1–2 mùa tùy tần suất đá.",
                        Content = "<p>1) Tháo giày bằng tay, không dùng chân kéo. 2) Loại bỏ bùn bằng bàn chải khô. 3) Lau sạch bằng khăn ẩm, không ngâm giày. 4) Tháo tất và để giày nơi thoáng — có thể dùng bình giữ form. 5) Kiểm tra đinh đế, thay nếu mòn. Giày đá bóng thường dùng được 1–2 mùa tùy tần suất đá.</p>",
                        Image = "giay-da-bong-adidas.jpg",
                        CreatedAt = new System.DateTime(2026, 5, 25),
                        IsActive = true
                    },
                    new PostModel
                    {
                        Title = "Trang Bị Cần Có Cho Buổi Tập Bóng Đá",
                        Summary = "Buổi tập cơ bản cần: giày phù hợp sân, quần short thoáng, áo thấm mồ hôi, tất bóng đá dày gót, bóng size đúng và bình nước. Thủ môn nên có găng tay riêng. Nên mang thêm áo khoác và balo để đựng giày.",
                        Content = "<p>Buổi tập cơ bản cần: giày phù hợp sân, quần short thoáng, áo thấm mồ hôi, tất bóng đá dày gót, bóng size đúng và bình nước. Thủ môn nên có găng tay riêng.</p><p>Nên mang thêm áo khoác và balo để đựng giày — tránh để giày ướt trong túi kín gây mốc và hỏng form đế.</p>",
                        Image = "quan-short-bong-da.jpg",
                        CreatedAt = new System.DateTime(2026, 5, 18),
                        IsActive = true
                    },
                    new PostModel
                    {
                        Title = "Tất Bóng Đá, Găng Thủ Môn Và Balo: Món Phụ Kiện Quan Trọng",
                        Summary = "Tất bóng đá dày ở mũi và gót giảm phồng rộp khi chạy. Găng thủ môn training có đệm ngón, bám bóng khi bắt. Balo đá bóng nên có ngăn riêng cho giày (tránh làm bẩn quần áo) và ngăn chứa bóng.",
                        Content = "<p>Tất bóng đá dày ở mũi và gót giảm phồng rộp khi chạy. Găng thủ môn training có đệm ngón, bám bóng khi bắt — khác hoàn toàn găng boxing.</p><p>Balo đá bóng nên có ngăn riêng cho giày (tránh làm bẩn quần áo) và ngăn chứa bóng. Băng đeo đội trưởng dùng chất co giãn, không siết quá tay khi đeo.</p>",
                        Image = "blog-phu-kien.jpg",
                        CreatedAt = new System.DateTime(2026, 5, 10),
                        IsActive = true
                    }
                };

                context.Posts.AddRange(posts);
                context.SaveChanges();
            }
        }
    }
}
