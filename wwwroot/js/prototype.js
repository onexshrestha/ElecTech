const products = [
    {
        id: 1,
        name: "Nova X Pro",
        category: "Smartphones",
        brand: "Nova",
        price: 119051,
        rating: 4.8,
        icon: "◈",
        specs: {
            Display: '6.7" OLED',
            RAM: "12 GB",
            Storage: "256 GB",
            Battery: "5000 mAh"
        }
    },

    {
        id: 2,
        name: "AeroBook 14",
        category: "Laptops",
        brand: "Aero",
        price: 148851,
        rating: 4.7,
        icon: "▱",
        specs: {
            Display: '14" IPS',
            RAM: "16 GB",
            Storage: "512 GB SSD",
            Battery: "70 Wh"
        }
    },

    {
        id: 3,
        name: "Volt Buds Max",
        category: "Audio",
        brand: "Volt",
        price: 19221,
        rating: 4.6,
        icon: "◉",
        specs: {
            Type: "ANC Earbuds",
            Battery: "36 hrs",
            Bluetooth: "5.4",
            Waterproof: "IPX5"
        }
    },

    {
        id: 4,
        name: "Pixel Tab Air",
        category: "Smartphones",
        brand: "Pixel",
        price: 74351,
        rating: 4.5,
        icon: "▭",
        specs: {
            Display: '11" LCD',
            RAM: "8 GB",
            Storage: "128 GB",
            Battery: "8000 mAh"
        }
    },

    {
        id: 5,
        name: "Aero Game G7",
        category: "Gaming",
        brand: "Aero",
        price: 104151,
        rating: 4.9,
        icon: "△",
        specs: {
            GPU: "8 GB",
            RAM: "16 GB",
            Storage: "1 TB SSD",
            Refresh: "165 Hz"
        }
    },

    {
        id: 6,
        name: "Volt Power Hub",
        category: "Accessories",
        brand: "Volt",
        price: 8791,
        rating: 4.4,
        icon: "⚡",
        specs: {
            Ports: "8-in-1",
            Power: "100 W",
            USB: "USB-C",
            Warranty: "2 Years"
        }
    },

    {
        id: 7,
        name: "Nova Watch X",
        category: "Accessories",
        brand: "Nova",
        price: 29651,
        rating: 4.7,
        icon: "○",
        specs: {
            Display: "AMOLED",
            Battery: "12 Days",
            GPS: "Built-in",
            Waterproof: "5 ATM"
        }
    },

    {
        id: 8,
        name: "Pixel Vision 4K",
        category: "Accessories",
        brand: "Pixel",
        price: 51901,
        rating: 4.6,
        icon: "□",
        specs: {
            Resolution: "4K",
            Refresh: "144 Hz",
            HDR: "Yes",
            Ports: "HDMI 2.1"
        }
    }
];


let currentProducts = [...products];

let cart = [];

let wishlist = [];

let compare = [];



function renderProducts() {

    const grid =
        document.getElementById("productGrid");

    if (!currentProducts.length) {

        grid.innerHTML =
            '<div class="muted">No products match your filters.</div>';

        return;
    }


    grid.innerHTML =
        currentProducts.map(product => `

            <article class="product-card">

                <button
                    class="heart"
                    onclick="toggleWishlist(${product.id})">

                    ${wishlist.includes(product.id)
                        ? "♥"
                        : "♡"}

                </button>


                <div class="product-placeholder">
                    ${product.icon}
                </div>


                <div class="meta">
                    ${product.category} · ${product.brand}
                </div>


                <h3>
                    ${product.name}
                </h3>


                <div class="meta">
                    ★★★★★ ${product.rating}
                </div>


                <div class="price">
                    Rs.${product.price}
                </div>


                <div class="product-actions">

                    <button
                        onclick="viewProduct(${product.id})">
                        Details
                    </button>

                    <button
                        class="add"
                        onclick="addCart(${product.id})">
                        Add to cart
                    </button>

                </div>


                <button
                    style="margin-top:7px;width:100%;border:0;background:none;font-size:11px"
                    onclick="toggleCompare(${product.id})">

                    ${
                        compare.includes(product.id)
                        ? "✓ Added to comparison"
                        : "⇄ Compare"
                    }

                </button>

            </article>

        `).join("");
}



function filterCategory(category) {

    document.getElementById("sectionTitle")
        .textContent =
        category === "All"
            ? "Explore Electronics"
            : category;


    currentProducts =
        category === "All"
            ? [...products]
            : products.filter(
                product =>
                    product.category === category
            );


    renderProducts();

    scrollToSection("products");
}



function searchProducts() {

    const search =
        document
            .getElementById("searchInput")
            .value
            .toLowerCase();


    currentProducts =
        products.filter(product =>

            (
                product.name +
                " " +
                product.category +
                " " +
                product.brand
            )
            .toLowerCase()
            .includes(search)

        );


    renderProducts();
}



function addCart(id) {

    const product =
        products.find(
            product => product.id === id
        );


    const existing =
        cart.find(
            item => item.id === id
        );


    if (existing) {

        existing.qty++;

    } else {

        cart.push({
            ...product,
            qty: 1
        });

    }


    updateCounts();

    toast(
        product.name +
        " added to cart"
    );
}



function toggleWishlist(id) {

    if (wishlist.includes(id)) {

        wishlist =
            wishlist.filter(
                item => item !== id
            );

    } else {

        wishlist.push(id);

    }


    updateCounts();

    renderProducts();

}



function toggleCompare(id) {

    if (compare.includes(id)) {

        compare =
            compare.filter(
                item => item !== id
            );

    } else {

        if (compare.length >= 3) {

            toast(
                "You can compare up to 3 products."
            );

            return;
        }

        compare.push(id);
    }


    updateCounts();

    renderProducts();

    renderCompareTray();
}



function updateCounts() {

    document.getElementById("cartCount")
        .textContent =
        cart.reduce(
            (total, item) =>
                total + item.qty,
            0
        );


    document.getElementById("wishCount")
        .textContent =
        wishlist.length;


    document.getElementById("compareCount")
        .textContent =
        compare.length;
}



function viewProduct(id) {

    const product =
        products.find(
            product => product.id === id
        );


    document.getElementById(
        "productDetails"
    ).innerHTML = `

        <div class="detail-grid">

            <div class="detail-placeholder">
                ${product.icon}
            </div>


            <div>

                <small class="muted">
                    ${product.category}
                    ·
                    ${product.brand}
                </small>


                <h2>
                    ${product.name}
                </h2>


                <div>
                    ★★★★★
                    ${product.rating}
                </div>


                <div class="price">
                    Rs.${product.price}
                </div>


                <p class="muted">
                    A detailed electronics product
                    page containing specifications,
                    compatibility information and
                    purchase actions.
                </p>


                <table class="specs">

                    ${
                        Object.entries(
                            product.specs
                        )
                        .map(
                            ([key, value]) => `
                                <tr>
                                    <td>${key}</td>
                                    <td>${value}</td>
                                </tr>
                            `
                        )
                        .join("")
                    }

                </table>


                <button
                    class="primary"
                    onclick="
                        addCart(${product.id});
                        closeModal('productModal');
                    ">

                    Add to Cart

                </button>

            </div>

        </div>

    `;


    openModal("productModal");
}



function openCompare() {

    if (!compare.length) {

        toast(
            "Select products using Compare first."
        );

        return;
    }


    const selected =
        compare.map(
            id =>
                products.find(
                    product =>
                        product.id === id
                )
        );


    document.getElementById(
        "compareTable"
    ).innerHTML = `

        <table class="compare-table">

            <tr>

                <th>
                    Specification
                </th>

                ${
                    selected
                        .map(
                            product =>
                                `<th>
                                    ${product.name}
                                </th>`
                        )
                        .join("")
                }

            </tr>


            ${
                [
                    ...new Set(
                        selected.flatMap(
                            product =>
                                Object.keys(
                                    product.specs
                                )
                        )
                    )
                ]
                .map(
                    specification => `

                        <tr>

                            <td>
                                ${specification}
                            </td>

                            ${
                                selected
                                    .map(
                                        product =>
                                            `<td>
                                                ${
                                                    product.specs[
                                                        specification
                                                    ] || "—"
                                                }
                                            </td>`
                                    )
                                    .join("")
                            }

                        </tr>

                    `
                )
                .join("")
            }

        </table>

    `;


    openModal("compareModal");
}



function showCart() {

    const content =
        document.getElementById(
            "cartContent"
        );


    if (!cart.length) {

        content.innerHTML =
            "<p>Your cart is empty.</p>";

    } else {

        content.innerHTML =
            cart.map(
                item => `

                    <div class="cart-row">

                        <div>

                            <strong>
                                ${item.name}
                            </strong>

                            <br>

                            <small>
                                Rs.${item.price}
                                ×
                                ${item.qty}
                            </small>

                        </div>


                        <button
                            onclick="removeCart(${item.id})">
                            Remove
                        </button>


                        <strong>
                            Rs.${item.price * item.qty}
                        </strong>

                    </div>

                `
            ).join("") +

            `

                <div class="cart-total">

                    Total:
                    Rs.
                    ${
                        cart.reduce(
                            (total, item) =>
                                total +
                                item.price *
                                item.qty,
                            0
                        )
                    }

                </div>


                <button
                    class="primary full"
                    onclick="
                        toast(
                            'Checkout demo opened'
                        )">

                    Proceed to Checkout

                </button>

            `;

    }


    openModal("cartModal");
}



function removeCart(id) {

    cart =
        cart.filter(
            item => item.id !== id
        );


    updateCounts();

    showCart();
}



function showWishlist() {

    if (!wishlist.length) {

        toast(
            "Your wishlist is empty."
        );

    } else {

        toast(
            wishlist.length +
            " item(s) in your wishlist."
        );

    }
}



function showTracking() {

    document.getElementById(
        "cartContent"
    ).innerHTML = `

        <h2>
            Delivery Tracking
        </h2>

        <p class="muted">
            Order #ET-2026-1048
        </p>


        <div class="track">

            <div class="step">
                <i class="dot"></i>

                <div>
                    <strong>
                        Order Placed
                    </strong>

                    <small>
                        Today · 10:20 AM
                    </small>
                </div>

            </div>


            <div class="step">
                <i class="dot"></i>

                <div>
                    <strong>
                        Packed
                    </strong>

                    <small>
                        Today · 1:40 PM
                    </small>
                </div>

            </div>


            <div class="step">
                <i class="dot"></i>

                <div>
                    <strong>
                        Out for Delivery
                    </strong>

                    <small>
                        Expected tomorrow
                    </small>
                </div>

            </div>

        </div>

    `;


    openModal("cartModal");
}



function openModal(id) {

    document
        .getElementById(id)
        .classList.add("show");
}



function closeModal(id) {

    document
        .getElementById(id)
        .classList.remove("show");
}



function toggleSidebar() {

    document
        .getElementById("sidebar")
        .classList.toggle("open");
}



function scrollToSection(id) {

    document
        .getElementById(id)
        .scrollIntoView({
            behavior: "smooth"
        });
}



function showHome() {

    location.reload();

}



function toast(message) {

    const toast =
        document.getElementById(
            "toast"
        );


    toast.textContent =
        message;


    toast.style.display =
        "block";


    clearTimeout(
        window.toastTimer
    );


    window.toastTimer =
        setTimeout(
            () => {
                toast.style.display =
                    "none";
            },
            2200
        );
}



window.onclick = function(event) {

    if (
        event.target.classList
            .contains("modal")
    ) {

        event.target
            .classList
            .remove("show");

    }

};


renderProducts();

updateCounts();