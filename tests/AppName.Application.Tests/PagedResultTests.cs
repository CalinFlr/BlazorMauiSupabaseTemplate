using AppName.Application.Common;
using FluentAssertions;

namespace AppName.Application.Tests;

public class PagedResultTests
{
    [Fact]
    public void TotalPages_Should_Calculate_Correctly()
    {
        var result = new PagedResult<string>([], TotalCount: 25, Page: 1, PageSize: 10);

        result.TotalPages.Should().Be(3); // ceil(25/10) = 3
    }

    [Fact]
    public void TotalPages_Should_Be_One_When_Count_Equals_PageSize()
    {
        var result = new PagedResult<string>([], TotalCount: 10, Page: 1, PageSize: 10);

        result.TotalPages.Should().Be(1);
    }

    [Fact]
    public void TotalPages_Should_Be_Zero_When_Empty()
    {
        var result = new PagedResult<string>([], TotalCount: 0, Page: 1, PageSize: 10);

        result.TotalPages.Should().Be(0);
    }

    [Fact]
    public void HasPreviousPage_Should_Be_False_On_First_Page()
    {
        var result = new PagedResult<string>([], TotalCount: 50, Page: 1, PageSize: 10);

        result.HasPreviousPage.Should().BeFalse();
    }

    [Fact]
    public void HasPreviousPage_Should_Be_True_On_Second_Page()
    {
        var result = new PagedResult<string>([], TotalCount: 50, Page: 2, PageSize: 10);

        result.HasPreviousPage.Should().BeTrue();
    }

    [Fact]
    public void HasNextPage_Should_Be_True_When_Not_On_Last_Page()
    {
        var result = new PagedResult<string>([], TotalCount: 50, Page: 1, PageSize: 10);

        result.HasNextPage.Should().BeTrue();
    }

    [Fact]
    public void HasNextPage_Should_Be_False_On_Last_Page()
    {
        var result = new PagedResult<string>([], TotalCount: 50, Page: 5, PageSize: 10);

        result.HasNextPage.Should().BeFalse();
    }

    [Fact]
    public void Items_Should_Be_Accessible()
    {
        var items = new List<string> { "a", "b", "c" };
        var result = new PagedResult<string>(items, TotalCount: 3, Page: 1, PageSize: 10);

        result.Items.Should().HaveCount(3);
        result.Items.Should().ContainInOrder("a", "b", "c");
    }
}
