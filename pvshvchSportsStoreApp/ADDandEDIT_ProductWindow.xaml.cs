using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace pvshvchSportsStoreApp
{
    /// <summary>
    /// Логика взаимодействия для ADDandEDIT_ProductWindow.xaml
    /// </summary>
    public partial class ADDandEDIT_ProductWindow : Window
    {

        private SportsStoreAppDB_Entities db = new SportsStoreAppDB_Entities();

        private Products currentProducts;

        private bool isEditMode = false;
        

        //1. Свойства для привязки//

            public string WindowTitle { get; set; }

            public string Name { get; set; }

            public string Category { get; set; }

            public decimal Price { get; set; }

            public int Quantity { get; set; }

            public string Status { get; set; }

            public string Manufacturer { get; set; }

            public string Article { get; set; }

            public string Description { get; set; }

            public decimal? Weight { get; set; }

            public string Size { get; set; }

            public string Color { get; set; }

            public string Material { get; set; }

            public DateTime AddedDate { get; set; }

            public bool IsEditMode => isEditMode;

        //1//


        //2. Конструктор для добавления нового товара//

            public ADDandEDIT_ProductWindow()
            {
                InitializeComponent();

                DataContext = this;

                isEditMode = false;

                WindowTitle = "Добавление товара";


                //2(A). Установка значений по умолчанию//

                    Price = 0;

                    Quantity = 0;

                    Status = "В наличии";

                    AddedDate = DateTime.Now;

                    LoadCategories();

                //2(A)//
            }

        //2//


        //3. Конструктор для редактирования существующего товара//

            public ADDandEDIT_ProductWindow(Products products) : this()
            {
                isEditMode = true;

                WindowTitle = "Редактирование товара";

                currentProducts = products;


                //3(A). Загружаем данные товара в форму//

                    LoadProductData();

                //3(A)//
            }

        //3//


        //4. Загрузка категорий в ComboBox//

            private void LoadCategories()
            {
                try
                {
                    var categories = db.Categories.ToList();

                    foreach (var category in categories)
                    {
                        cmbCategory.Items.Add(category.Name);
                    }

                    if (cmbCategory.Items.Count > 0)
                    {
                        cmbCategory.SelectedIndex = 0;
                    }
                }

                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

        //4//


        //5. Загрузка данных товара для редактирования//

            private void LoadProductData()
            {
                if (currentProducts == null) return;

                try
                {
                    //5(A). Заполняем основные поля//

                        Name = currentProducts.Name;

                        Quantity = currentProducts.Quantity;

                        Price = currentProducts.Price;

                        AddedDate = currentProducts.AddedDate;

                        Status = currentProducts.Status;

                        Manufacturer = currentProducts.Manufacturer;

                        Article = currentProducts.Article;

                        Description = currentProducts.Description;

                        Weight = currentProducts.Weight;

                        Size = currentProducts.Size;

                        Color = currentProducts.Color;

                        Material = currentProducts.Material;

                    //5(A)//


                    //5(B). Загружаем категорию//

                        if (currentProducts.Categories != null)
                        {
                            Category = currentProducts.Categories.Name;

                            cmbCategory.Text = Category;
                        }

                    //5(B)//


                    //5(C). Обновляем привязки//

                        txtName.Text = Name;

                        txtPrice.Text = Price.ToString();

                        txtQuantity.Text = Quantity.ToString();

                        txtManufacturer.Text = Manufacturer;

                        txtArticle.Text = Article;

                        txtDescription.Text = Description;

                        txtWeight.Text = Weight?.ToString() ?? "";

                        txtSize.Text = Size;

                        txtColor.Text = Color;

                        txtMaterial.Text = Material;

                    //5(C)//


                    //5(D). Устанавливаем выбранный статус в ComboBox//

                        foreach (ComboBoxItem item in cmbStatus.Items)
                        {
                            if (item.Content.ToString() == Status)
                            {
                                cmbStatus.SelectedItem = item;

                                break;
                            }
                        }

                    //5(D)//
                }

                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки данных товара: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }

        //5//


        //6. Проверка валидности данных//

            private bool ValidateInput()
            {
                //6(A). Проверка наименования//

                    if (string.IsNullOrWhiteSpace(txtName.Text))
                    {
                        MessageBox.Show
                            (
                                "Введите наименование товара", "Ошибка",

                                MessageBoxButton.OK, MessageBoxImage.Warning
                            );

                        txtName.Focus();

                        return false;

                    }

                //6(A)//


                //6(B). Проверка категории//

                    if (cmbCategory.SelectedItem == null && string.IsNullOrWhiteSpace(cmbCategory.Text))
                    {
                        MessageBox.Show
                            (
                                "Выберите категорию товара", "Ошибка",

                                MessageBoxButton.OK, MessageBoxImage.Warning
                            );

                        cmbCategory.Focus();

                        return false;
                    }

                //6(B)//


                //6(C). Проверка цены//

                    decimal price;

                    if (!decimal.TryParse(txtPrice.Text, out price) || price < 0)
                    {
                        MessageBox.Show
                            (
                                "Введите корректную цену (положительное число)", "Ошибка",

                                MessageBoxButton.OK, MessageBoxImage.Warning
                            );

                        txtPrice.Focus();

                        return false;
                    }

                //6(C)//


                //6(D). Проверка количества//

                    int quantity;

                    if (!int.TryParse(txtQuantity.Text, out quantity) || quantity < 0)
                    {
                        MessageBox.Show
                            (
                                "Введите корректное количество (целое неотрицательное число)", "Ошибка",

                                MessageBoxButton.OK, MessageBoxImage.Warning
                            );

                        txtQuantity.Focus();
                    }

                //6(D)//


                //6(E). Проверка артикула на уникальность (только для новых товаров или при изменении)//

                    string article = txtArticle.Text.Trim();

                    if (string.IsNullOrWhiteSpace(article))
                    {
                        var existingProduct = db.Products.FirstOrDefault(p => p.Article == article);

                        if (existingProduct != null && (currentProducts == null || existingProduct.Id != currentProducts.Id))
                        {
                            MessageBox.Show
                            (
                                "Товар с таким артикулом уже существует", "Ошибка",

                                MessageBoxButton.OK, MessageBoxImage.Warning
                            );

                            txtArticle.Focus();

                            return false;
                        }
                    }

                    return true;

                //6(E)//
            }


        //6//


        //7. Сохранение товара//

            private void SaveButton_Click( object sender, EventArgs e)
            {
                try
                {
                    if (!ValidateInput()) return;

                    //7(A). Получаем данные из формы//

                        string productName = txtName.Text.Trim();

                        string categoryName = cmbCategory.Text.Trim();

                        decimal price = decimal.Parse(txtPrice.Text);

                        int quantity = int.Parse(txtQuantity.Text);

                        string status = (cmbStatus.SelectedItem as ComboBoxItem)?.Content.ToString() ?? GetStatusByQuantity(quantity);

                    //7(A)//


                    //7(B). Получаем дополнительные данные//

                        string manufacturer = txtManufacturer.Text.Trim();

                        string article = string.IsNullOrWhiteSpace(txtArticle.Text) ? null : txtArticle.Text.Trim();

                        string description = txtDescription.Text.Trim();

                        decimal? weight = string.IsNullOrWhiteSpace(txtWeight.Text) ? (decimal?)null : decimal.Parse(txtWeight.Text);

                        string size = txtSize.Text.Trim();

                        string color = txtColor.Text.Trim();

                        string material = txtMaterial.Text.Trim();

                    //7(B)//


                    //7(C). Находим или создаем категорию//

                        var category = db.Categories.FirstOrDefault(c => c.Name == categoryName);

                        if (category == null)
                        {
                            //7(C(A)). Если категории нет, создаем новую//

                                category = new Categories
                                {
                                    Name = categoryName,

                                    Description = null
                                };

                                db.Categories.Add(category);

                                db.SaveChanges();

                            //7(C(A))//
                        }

                        if (isEditMode && currentProducts != null)
                        {
                            //7(C(B)). Редактирование существующего товара//

                                currentProducts.Name = productName;

                                currentProducts.CategoryId = category.Id;

                                currentProducts.Price = price;

                                currentProducts.Quantity = quantity;

                                currentProducts.Status = status;

                                currentProducts.Manufacturer = manufacturer;

                                currentProducts.Article = article;

                                currentProducts.Description = description;

                                currentProducts.Weight = weight;

                                currentProducts.Size = size;

                                currentProducts.Color = color;

                                currentProducts.Material = material;

                                db.SaveChanges();

                                MessageBox.Show
                                    (
                                        "Товар успешно обновлён", "Успех",

                                        MessageBoxButton.OK, MessageBoxImage.Information
                                    );

                            //7(C(B))//
                        }

                        else
                        {
                            //7(C(C)) Добавление нового товара//

                                var newProduct = new Products
                                {
                                    Name = productName,

                                    CategoryId = category.Id,

                                    Price = price,

                                    Quantity = quantity,

                                    Status = status,

                                    AddedDate = DateTime.Now,

                                    Manufacturer = manufacturer,

                                    Article = article,

                                    Description = description,

                                    Weight = weight,

                                    Size = size,

                                    Color = color,

                                    Material = material
                                };

                                db.Products.Add(newProduct);

                                db.SaveChanges();

                                MessageBox.Show
                                    (
                                    "Товар успешно добавлен", "Успех",

                                    MessageBoxButton.OK, MessageBoxImage.Information
                                    );

                            //7(C(C))//
                        }

                        DialogResult = true;

                        Close();

                    //7(C)//
                }

                catch (FormatException ex)
                {
                    MessageBox.Show
                        (
                        "Ошибка формата данных. Проверьте правильность ввода числовых полей.",

                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning
                        );
                }

                catch (Exception ex)
                {
                    MessageBox.Show
                        (
                            $"Ошибка сохранения товара: {ex.Message}",

                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error
                        );
                }


            }

        //7//


        //8. Определение статуса по количеству//

            private string GetStatusByQuantity(int quantity)

            {

                if (quantity <= 0)

                    return "Нет в наличии";

                else if (quantity < 10)

                    return "Мало";

                else

                    return "В наличии";

            }

        //8//


        //9. Отмена//

            private void CancelButton_Click(object sender, RoutedEventArgs e)

            {

                var result = MessageBox.Show("Вы уверены, что хотите отменить изменения?",

                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);



                if (result == MessageBoxResult.Yes)

                {

                    DialogResult = false;

                    this.Close();

                }

            }



        //9//


        //10. Закрытие окна//

            private void CloseButton_Click(object sender, RoutedEventArgs e)

            {

                CancelButton_Click(sender, e);

            }

        //10//


        //11. Обработка изменения количества для автоматического обновления статуса//

            private void txtQuantity_TextChanged(object sender, TextChangedEventArgs e)

            {

                try

                {

                    if (int.TryParse(txtQuantity.Text, out int quantity))

                    {

                        string newStatus = GetStatusByQuantity(quantity);



                        //11(A). Обновляем статус в ComboBox//

                        foreach (ComboBoxItem item in cmbStatus.Items)

                        {

                            if (item.Content.ToString() == newStatus)

                            {

                                cmbStatus.SelectedItem = item;

                                break;

                            }

                        }

                        //11(A)//

                    }

                }

                catch { }

            }



        //11//


        //12. Освобождение ресурсов//

            protected override void OnClosed(EventArgs e)

            {

                db?.Dispose();

                base.OnClosed(e);

            }

        //12//
    }
}
