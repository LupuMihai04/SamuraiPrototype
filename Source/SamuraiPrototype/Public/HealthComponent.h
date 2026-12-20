// Fill out your copyright notice in the Description page of Project Settings.


#pragma once

#include "CoreMinimal.h"
#include "Components/ActorComponent.h"
#include "HealthComponent.generated.h"

DECLARE_DYNAMIC_MULTICAST_DELEGATE_TwoParams(
    FOnHealthChanged,
    float, CurrentHealth,
    float, MaxHealth
);

UCLASS(ClassGroup = (Custom), meta = (BlueprintSpawnableComponent))
class SAMURAIPROTOTYPE_API UHealthComponent : public UActorComponent
{
    GENERATED_BODY()

public:
    UHealthComponent();

    UPROPERTY(BlueprintAssignable, Category = "Health|Events")
    FOnHealthChanged OnHealthChanged;

    // Reduce health by the specified amount.
    UFUNCTION(BlueprintCallable, Category = "Health")
    void ApplyDamage(float DamageAmount);

    // Restore health by the specified amount.
    UFUNCTION(BlueprintCallable, Category = "Health")
    void Heal(float HealAmount);

    // Returns true if the character has no health left.
    UFUNCTION(BlueprintPure, Category = "Health")
    bool IsDead() const;

    UFUNCTION(BlueprintPure, Category = "Health")
    float GetCurrentHealth() const { return CurrentHealth; }

    UFUNCTION(BlueprintPure, Category = "Health")
    float GetMaxHealth() const { return MaxHealth; }

protected:
    virtual void BeginPlay() override;

    UPROPERTY(EditDefaultsOnly, BlueprintReadOnly,
        Category = "Health", meta = (ClampMin = "1.0"))
    float MaxHealth = 100.f;

private:
    UPROPERTY(VisibleInstanceOnly, Category = "Health")
    float CurrentHealth = 100.f;
};

