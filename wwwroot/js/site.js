document.querySelectorAll("[data-quantity-control]").forEach((control) => {
  const input = control.querySelector("input");
  const minus = control.querySelector("[data-quantity-minus]");
  const plus = control.querySelector("[data-quantity-plus]");

  minus?.addEventListener("click", () => {
    input.value = Math.max(1, Number(input.value || 1) - 1);
  });

  plus?.addEventListener("click", () => {
    input.value = Number(input.value || 1) + 1;
  });
});
