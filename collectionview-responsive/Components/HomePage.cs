namespace collectionview_responsive.Components;

partial class HomePage : Component
{
    List<string> _imageList = [
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
        "dotnet_bot.png",
    ];
    public override VisualNode Render()
    {
        MauiReactor.IItemsLayout itemsLayout;
        var widthDp = DeviceDisplay.MainDisplayInfo.Width / DeviceDisplay.MainDisplayInfo.Density;
        if (widthDp >= 1024)
        {
            itemsLayout = new VerticalGridItemsLayout(3)
                .HorizontalItemSpacing(10);
        }
        else
        {
            itemsLayout = new VerticalGridItemsLayout(2)
                .HorizontalItemSpacing(10);
        }

        return ContentPage(
            CollectionView()
                .ItemsSource(_imageList ?? [], item =>
                    Image()
                        .Aspect(Aspect.AspectFill)
                        .Source(item)
                )
                .ItemsLayout(itemsLayout)
                // re-render when device rotation occurs
                .OnSizeChanged(() => Invalidate())
        );
    }
}
