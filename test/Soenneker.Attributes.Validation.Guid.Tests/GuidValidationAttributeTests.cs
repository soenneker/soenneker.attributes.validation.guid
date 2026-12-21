using AwesomeAssertions;
using Soenneker.Tests.Unit;

namespace Soenneker.Attributes.Validation.Guid.Tests;

public sealed class GuidValidationAttributeTests : UnitTest
{
    [Test]
    public void Default()
    {

    }

    [Test]
    public void Valid_guid_should_validate()
    {
        var attribute = new GuidValidationAttribute();

        var value = Faker.Random.Guid().ToString();

        bool result = attribute.IsValid(value);

        result.Should().BeTrue();
    }

    [Test]
    public void Null_value_should_not_validate()
    {
        var attribute = new GuidValidationAttribute();

        string? value = null;

        bool result = attribute.IsValid(value);

        result.Should().BeFalse();
    }

    [Test]
    public void Invalid_guid_should_not_validate()
    {
        var attribute = new GuidValidationAttribute();

        string value = Faker.Random.String(5);

        bool result = attribute.IsValid(value);

        result.Should().BeFalse();
    }

    [Test]
    public void Empty_guid_should_not_validate()
    {
        var attribute = new GuidValidationAttribute();

        var value = System.Guid.Empty.ToString();

        bool result = attribute.IsValid(value);

        result.Should().BeFalse();
    }

    [Test]
    public void Non_string_value_should_not_validate()
    {
        var attribute = new GuidValidationAttribute();

        bool result = attribute.IsValid(123);

        result.Should().BeFalse();
    }

    [Test]
    public void Context_validation_keeps_the_field_name()
    {
        var validator = new GuidValidationAttribute();
        var context = new System.ComponentModel.DataAnnotations.ValidationContext(this) { MemberName = "Id" };
        validator.IsValid("bad").Should().BeFalse();
        validator.GetValidationResult("bad", context)!.ErrorMessage.Should().Be(GuidValidationAttribute.GetErrorMessage("Id"));
    }
}
